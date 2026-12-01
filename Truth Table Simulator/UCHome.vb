Public Class UCHome
    Dim builtExpression As String = ""
    Dim userExpression As String = ""

    Public Sub New()
        InitializeComponent()
        ' Initialize the DataGridView
        InitializeDataGridView()

        ' Disable the Enter button initially
        EnterBtn.Enabled = False
    End Sub

    ' Remove the duplicate declaration of dgvTruthTable

    Private Sub InitializeDataGridView()
        ' Check if the DataGridView is already initialized
        If dgvTruthTable Is Nothing Then
            dgvTruthTable = New DataGridView()
            dgvTruthTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvTruthTable.Dock = DockStyle.Fill
            Me.Controls.Add(dgvTruthTable)
        End If
    End Sub

    Private Sub UpdateOutputFormat()
        ' This method will update the output format option
        ' You can implement it according to your specific requirements
    End Sub

    Public Sub EnterBtn_Click(sender As Object, e As EventArgs) Handles EnterBtn.Click
        ' Build expression string
        builtExpression = txtExpression.Text

        ' Validate expression
        If Not ValidateExpression(builtExpression) Then
            MessageBox.Show("Invalid expression. Please use valid symbols and parentheses.")
            Exit Sub
        End If

        ' Create instance of BoolExpr class
        Dim boolExpr As New BoolExpr(builtExpression)

        ' Get boolean variables
        Dim variables As List(Of Char) = boolExpr.GetBoolVars()

        ' Create DataTable for truth table
        Dim truthTable As New DataTable()

        ' Add columns for boolean variables, expression, and result
        For Each var As Char In variables
            truthTable.Columns.Add("Variable " & var)
        Next
        truthTable.Columns.Add("Expression")
        truthTable.Columns.Add("Result")

        ' Generate combinations of boolean values
        Dim combinations As List(Of Boolean()) = GenerateCombinations(variables.Count)

        ' Evaluate expression for each combination and add to DataTable
        For Each combo In combinations
            Dim newRow As DataRow = truthTable.NewRow()
            For i As Integer = 0 To variables.Count - 1
                newRow("Variable " & variables(i)) = combo(i)
                boolExpr.SetValue(variables(i), combo(i))
            Next
            newRow("Expression") = builtExpression
            Dim result As Boolean = boolExpr.Solve()

            ' Format the result based on the selected output format
            Select Case True
                Case rbBinary.Checked
                    newRow("Result") = If(result, "1", "0")
                Case rbTF.Checked
                    newRow("Result") = If(result, "T", "F")
                Case rbBoth.Checked
                    newRow("Result") = If(result, "T (1)", "F (0)")
            End Select

            truthTable.Rows.Add(newRow)
        Next

        ' Display truth table in DataGridView
        dgvTruthTable.DataSource = truthTable

        ' Convert rows of variables to desired format
        For Each column As DataColumn In truthTable.Columns
            If column.ColumnName.StartsWith("Variable") Then
                For Each row As DataRow In truthTable.Rows
                    Dim formattedValue As String = ""
                    ' Format the variable value based on the selected output format
                    Select Case True
                        Case rbBinary.Checked
                            formattedValue = If(row(column.ColumnName), "1", "0")
                        Case rbTF.Checked
                            formattedValue = If(row(column.ColumnName), "T", "F")
                        Case rbBoth.Checked
                            formattedValue = If(row(column.ColumnName), "T (1)", "F (0)")
                    End Select
                    row(column.ColumnName) = formattedValue
                Next
            End If
        Next
    End Sub

    Private Function GenerateCombinations(variableCount As Integer) As List(Of Boolean())
        Dim combinations As New List(Of Boolean())
        Dim totalCombinations = 1 << variableCount
        For i As Integer = 0 To totalCombinations - 1
            Dim combo(variableCount - 1) As Boolean
            For j As Integer = 0 To variableCount - 1
                combo(j) = (i And (1 << j)) <> 0
            Next
            combinations.Add(combo)
        Next
        Return combinations
    End Function

    Private Function ValidateExpression(expression As String) As Boolean
        Dim validSymbols As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789~*+^()<>=→↔∧∨"
        Dim i As Integer = 0

        While i < expression.Length
            Dim ch As Char = expression(i)

            If Not validSymbols.Contains(ch) Then
                Return False
            End If

            ' Check for multi-character operators
            If ch = "="c AndAlso i + 1 < expression.Length AndAlso expression(i + 1) = ">"c Then
                i += 1 ' Skip the next character as we have processed the two-character operator
            ElseIf ch = "<"c AndAlso i + 2 < expression.Length AndAlso expression(i + 1) = "="c AndAlso expression(i + 2) = ">"c Then
                i += 2 ' Skip the next two characters as we have processed the three-character operator
            End If

            i += 1
        End While

        Dim openParenCount As Integer = expression.Count(Function(c) c = "("c)
        Dim closeParenCount As Integer = expression.Count(Function(c) c = ")"c)
        Return openParenCount = closeParenCount
    End Function

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles ClrBtn.Click
        txtExpression.Text = ""
    End Sub

    Private Sub btnVariableA_Click(sender As Object, e As EventArgs) Handles btnVariableA.Click
        txtExpression.Text &= "A"
    End Sub

    Private Sub btnVariableB_Click(sender As Object, e As EventArgs) Handles btnVariableB.Click
        txtExpression.Text &= "B"
    End Sub

    Private Sub btnVariableC_Click(sender As Object, e As EventArgs) Handles btnVariableC.Click
        txtExpression.Text &= "C"
    End Sub

    Private Sub btnVariableD_Click(sender As Object, e As EventArgs) Handles btnVariableD.Click
        txtExpression.Text &= "D"
    End Sub

    Private Sub btnNot_Click(sender As Object, e As EventArgs) Handles btnNot.Click
        txtExpression.Text &= "~"
    End Sub

    Private Sub btnAnd_Click(sender As Object, e As EventArgs) Handles btnAnd.Click
        txtExpression.Text &= "∧"
    End Sub

    Private Sub btnOr_Click(sender As Object, e As EventArgs) Handles btnOr.Click
        txtExpression.Text &= "∨"
    End Sub

    Private Sub btnImplication_Click(sender As Object, e As EventArgs) Handles btnImplication.Click
        txtExpression.Text &= "→"
    End Sub

    Private Sub btnOpenParen_Click(sender As Object, e As EventArgs) Handles OpenParen.Click
        txtExpression.Text &= "("
    End Sub

    Private Sub btnCloseParen_Click(sender As Object, e As EventArgs) Handles CloseParen.Click
        txtExpression.Text &= ")"
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles resultTB.Enter
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
    End Sub

    Private Sub TextBox1_TextChanged_1(sender As Object, e As EventArgs) Handles txtExpression.TextChanged
    End Sub

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to Save your project?", "Confirm Save Project", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            txtExpression.Clear()
            MessageBox.Show("Your project has been saved successfully!", "Project Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btn_clearall_Click(sender As Object, e As EventArgs) Handles btn_clearall.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to Clear All? All entered information will be lost.", "Clear All", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            txtExpression.Clear()
            dgvTruthTable.DataSource = Nothing ' Clear textboxes
            txtExpression.Clear()
            tbStatementA.Clear()
            tbStatementB.Clear()
            tbOutput.Clear()

            ' Clear DataGridView
            dgvTruthTable.DataSource = Nothing

            ' Clear radio buttons
            rbBinary.Checked = False
            rbTF.Checked = False
            rbBoth.Checked = False
            rbAnd.Checked = False
            rbOr.Checked = False
            rbImplication.Checked = False
            rbBicon.Checked = False

            ' Clear checkboxes
            cbNegateStatementA.Checked = False
            cbNegateStatementB.Checked = False
            MessageBox.Show("Project data cleared successfully!", "Clear All", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles lblResult.Click
    End Sub

    Private Sub DataGridView2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)
    End Sub

    Private Sub dgvTruthTable_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTruthTable.CellContentClick
        ' Handle DataGridView cell content click event here
        ' For example, you can display the content of the clicked cell
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            MessageBox.Show("Clicked on cell: " & dgvTruthTable.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString())
        End If
    End Sub

    Private Sub btnBiconditional_Click(sender As Object, e As EventArgs) Handles btnBiconditional.Click
        txtExpression.Text &= "↔"
    End Sub

    Private Sub rbBinary_CheckedChanged(sender As Object, e As EventArgs) Handles rbBinary.CheckedChanged
        If rbBinary.Checked Then
            ' Update the output format option
            UpdateOutputFormat()
            ' Enable the Enter button
            EnterBtn.Enabled = True
        End If
    End Sub

    Private Sub rbTF_CheckedChanged(sender As Object, e As EventArgs) Handles rbTF.CheckedChanged
        If rbTF.Checked Then
            ' Update the output format option
            UpdateOutputFormat()
            ' Enable the Enter button
            EnterBtn.Enabled = True
        End If
    End Sub

    Private Sub rbBoth_CheckedChanged(sender As Object, e As EventArgs) Handles rbBoth.CheckedChanged
        If rbBoth.Checked Then
            ' Update the output format option
            UpdateOutputFormat()
            ' Enable the Enter button
            EnterBtn.Enabled = True
        End If
    End Sub

    Private Sub cbNegateStatementA_CheckedChanged(sender As Object, e As EventArgs) Handles cbNegateStatementA.CheckedChanged
        ' No additional logic needed, checkboxes handle their own state
    End Sub

    ' Event handler for negating statement B
    Private Sub cbNegateStatementB_CheckedChanged(sender As Object, e As EventArgs) Handles cbNegateStatementB.CheckedChanged
        ' No additional logic needed, checkboxes handle their own state
    End Sub

    ' Event handler for AND logical operator
    Private Sub rbAnd_CheckedChanged(sender As Object, e As EventArgs) Handles rbAnd.CheckedChanged
        ' No need to uncheck the radio button manually
    End Sub

    ' Event handler for OR logical operator
    Private Sub rbOr_CheckedChanged(sender As Object, e As EventArgs) Handles rbOr.CheckedChanged
        ' No need to uncheck the radio button manually
    End Sub

    ' Event handler for IMPLICATION logical operator
    Private Sub rbImplication_CheckedChanged(sender As Object, e As EventArgs) Handles rbImplication.CheckedChanged
        ' No need to uncheck the radio button manually
    End Sub

    ' Event handler for BICONDITIONAL logical operator
    Private Sub rbBicon_CheckedChanged(sender As Object, e As EventArgs) Handles rbBicon.CheckedChanged
        ' No need to uncheck the radio button manually
    End Sub

    ' Event handler for Generate button click
    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        ' Step 1: Get user input for the sentences
        Dim sentence1 As String = tbStatementA.Text
        Dim sentence2 As String = tbStatementB.Text

        ' Step 2: Check if the sentences need to be negated
        If cbNegateStatementA.Checked Then
            sentence1 = NegateSentence(sentence1)
        End If

        If cbNegateStatementB.Checked Then
            sentence2 = NegateSentence(sentence2)
        End If

        ' Step 3: Apply logical operation based on user's choice
        Dim result As String = ""

        If rbAnd.Checked Then
            result = sentence1 & " and " & sentence2
        ElseIf rbOr.Checked Then
            result = sentence1 & " or " & sentence2
        ElseIf rbImplication.Checked Then
            result = sentence1 & " implies " & sentence2
        ElseIf rbBicon.Checked Then
            result = sentence1 & " if and only if " & sentence2
        End If

        ' Step 4: Display the result in the TextBox within panelOutput
        tbOutput.Text = result
    End Sub

    ' Function to negate a sentence
    Private Function NegateSentence(sentence As String) As String
        ' Check if the sentence is already negated
        If sentence.Trim().ToLower().StartsWith("not ") Then
            ' Remove the existing "not" word
            sentence = sentence.Substring(4).Trim()
        Else
            Dim words As String() = sentence.Split(" "c)
            Dim negatableWords As String() = {"is", "are", "have", "has", "can", "could", "will", "would", "should", "may", "might", "do", "did"}

            For i As Integer = 0 To words.Length - 1
                If Array.IndexOf(negatableWords, words(i).ToLower()) >= 0 Then
                    words(i) &= " not"
                    Exit For ' Only negate the first negatable word
                End If
            Next

            sentence = String.Join(" ", words)
        End If

        Return sentence
    End Function

    ' Event handler for panel output paint event
    Private Sub panelOutput_Paint(sender As Object, e As PaintEventArgs) Handles panelOutput.Paint
        ' Custom painting code for panelOutput if needed
    End Sub

    Private Sub btnClrStatementA_Click(sender As Object, e As EventArgs) Handles btnClrStatementA.Click
        tbStatementA.Text = ""
    End Sub

    Private Sub btnClrStatementB_Click(sender As Object, e As EventArgs) Handles btnClrStatementB.Click
        tbStatementB.Text = ""
    End Sub

    Private Sub Label3_Click_1(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click

    End Sub

    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles Label10.Click

    End Sub
End Class

Public Class BoolExpr
    Private Expression As List(Of Token)
    Private Const MismatchParenErrorMsg As String = "Error! Mismatched parenthesis in your expression!"

    Public Sub New(input As String)
        Expression = Token.Tokenize(input)
        InsertANDs()
        Expression = ShuntingYard(Expression)
    End Sub

    Public Function Solve() As Boolean
        Dim stack As New Stack(Of Boolean)()
        For Each t As Token In Expression
            If t.Category = Token.TokenCategory.Bool Then
                stack.Push(t.BoolVal)
            ElseIf t.Category = Token.TokenCategory.Op Then
                If t.ArgCount > stack.Count Then
                    MessageBox.Show("The user has not input sufficient values in the expression!")
                End If
                Select Case t.Symbol
                    Case "∨"c
                        stack.Push(stack.Pop() Or stack.Pop())
                    Case "∧"c
                        stack.Push(stack.Pop() And stack.Pop())
                    Case "~"c
                        stack.Push(Not stack.Pop())
                    Case "↔"c ' Biconditional <=> (represented by < in Token class)
                        Dim a = stack.Pop()
                        Dim b = stack.Pop()
                        stack.Push(a = b)
                    Case "→"c ' Implication => (represented by > in Token class)
                        Dim a = stack.Pop()
                        Dim b = stack.Pop()
                        stack.Push(Not b Or a)
                    Case Else
                        MessageBox.Show("Error: Invalid operation!!")
                End Select
            End If
        Next
        If stack.Count > 1 Then Throw New Exception("Error: The user input has too many values.")
        Return stack.Pop()
    End Function



    Private Function ShuntingYard(list As List(Of Token)) As List(Of Token)
        Dim outputQueue As New List(Of Token)()
        Dim operatorStack As New Stack(Of Token)()

        For Each t As Token In list
            If t.Category = Token.TokenCategory.Bool Then
                outputQueue.Add(t)
            ElseIf t.Category = Token.TokenCategory.Op Then
                While (operatorStack.Count > 0) AndAlso (operatorStack.Peek().Category = Token.TokenCategory.Op) AndAlso ((t.IsLeftAssoc AndAlso t.Precedence <= operatorStack.Peek().Precedence) OrElse (Not t.IsLeftAssoc AndAlso t.Precedence < operatorStack.Peek().Precedence))
                    outputQueue.Add(operatorStack.Pop())
                End While
                operatorStack.Push(t)
            ElseIf t.Category = Token.TokenCategory.LeftParen Then
                operatorStack.Push(t)
            ElseIf t.Category = Token.TokenCategory.RightParen Then
                Try
                    While operatorStack.Peek().Category <> Token.TokenCategory.LeftParen
                        outputQueue.Add(operatorStack.Pop())
                    End While
                    operatorStack.Pop()
                Catch ex As InvalidOperationException
                    Throw New Exception(MismatchParenErrorMsg)
                End Try
            End If
        Next

        While operatorStack.Count > 0
            If operatorStack.Peek().Category = Token.TokenCategory.LeftParen OrElse operatorStack.Peek().Category = Token.TokenCategory.RightParen Then
                Throw New Exception(MismatchParenErrorMsg)
            End If
            outputQueue.Add(operatorStack.Pop())
        End While
        Return outputQueue
    End Function

    Private Sub InsertANDs()
        Dim a As Integer = 0, b As Integer = 1
        While b < Expression.Count
            If (Expression(a).Category = Token.TokenCategory.Bool AndAlso Expression(b).Category = Token.TokenCategory.LeftParen) OrElse (Expression(a).Category = Token.TokenCategory.Bool AndAlso Expression(b).Category = Token.TokenCategory.Bool) OrElse (Expression(a).Category = Token.TokenCategory.RightParen AndAlso Expression(b).Category = Token.TokenCategory.LeftParen) OrElse (Expression(a).Category = Token.TokenCategory.RightParen AndAlso Expression(b).Category = Token.TokenCategory.Bool) OrElse (Expression(a).Symbol = "'"c AndAlso Expression(b).Category = Token.TokenCategory.Bool) OrElse (Expression(a).Symbol = "'"c AndAlso Expression(b).Category = Token.TokenCategory.LeftParen) Then
                Expression.Insert(b, New Token("*"c, Token.TokenCategory.Op, 4))
                a += 1
                b += 1
            End If
            a += 1
            b += 1
        End While
    End Sub

    Public Function GetBoolVars() As List(Of Char)
        Dim boolVars As New List(Of Char)()
        For Each t As Token In Expression
            If t.Category = Token.TokenCategory.Bool AndAlso t.IsVariable Then
                boolVars.Add(t.Symbol)
            End If
        Next
        boolVars = boolVars.Distinct().ToList()
        boolVars.Sort()
        Return boolVars
    End Function

    Public Function SetValue(c As Char, val As Boolean) As Boolean
        Dim success As Boolean = False
        Dim ch As Char = Char.ToUpper(c)
        For Each t As Token In Expression
            If t.Symbol = ch Then
                t.BoolVal = val
                success = True
            End If
        Next
        Return success
    End Function
End Class

Public Class Token
    Public Enum TokenCategory
        Undefined
        Bool
        Op
        LeftParen
        RightParen
    End Enum

    Public Property Precedence As Integer
    Public Property Category As TokenCategory
    Public Property Symbol As Char
    Public Property IsLeftAssoc As Boolean
    Public Property BoolVal As Boolean
    Public Property IsVariable As Boolean
    Public Property ArgCount As Integer

    Public Sub New(symbol As Char, Optional cat As TokenCategory = TokenCategory.Undefined, Optional precedence As Integer = -1, Optional argCount As Integer = 0, Optional isLeftAssoc As Boolean = True)
        If cat = TokenCategory.Bool Then IsVariable = True
        Me.Category = cat
        Me.Symbol = symbol
        Me.Precedence = precedence
        Me.IsLeftAssoc = isLeftAssoc
        Me.ArgCount = argCount
    End Sub

    Public Sub New(symbol As Char, boolVal As Boolean)
        Me.Category = TokenCategory.Bool
        Me.BoolVal = boolVal
        Me.Symbol = symbol
    End Sub

    Public Overrides Function ToString() As String
        Return String.Format("Category: {0}" & vbCrLf & "Value: {1}" & vbCrLf & "Precedence: {2}" & vbCrLf & "Associativity: {3}" & vbCrLf, Category.ToString(), If(Symbol = Nothing, BoolVal.ToString(), Symbol.ToString()), Precedence, If(IsLeftAssoc, "left", "right"))
    End Function

    Public Shared Function Tokenize(input As String) As List(Of Token)
        Dim result As New List(Of Token)()
        input = System.Text.RegularExpressions.Regex.Replace(input, "\s+", "")
        For Each c As Char In input
            If Char.IsLetter(c) Then
                result.Add(New Token(Char.ToUpper(c), TokenCategory.Bool))
                Continue For
            End If
            Select Case c
                Case "0"c
                    result.Add(New Token(c, False))
                Case "1"c
                    result.Add(New Token(c, True))
                Case "("c
                    result.Add(New Token(c, TokenCategory.LeftParen))
                Case ")"c
                    result.Add(New Token(c, TokenCategory.RightParen))
                Case "∨"c
                    result.Add(New Token(c, TokenCategory.Op, 2, 2))
                Case "∧"c
                    result.Add(New Token(c, TokenCategory.Op, 4, 2))
                Case "~"c
                    result.Add(New Token(c, TokenCategory.Op, 5, 1, False))
                Case "↔"c
                    result.Add(New Token(c, TokenCategory.Op, 1, 2)) ' Biconditional <=> (precedence = 1)
                Case "→"c
                    result.Add(New Token(c, TokenCategory.Op, 3, 2)) ' Implication => (precedence = 3)
                Case Else
                    Throw New Exception("Unable to tokenize. Make sure all characters are valid.")
            End Select
        Next
        Return result
    End Function
End Class

