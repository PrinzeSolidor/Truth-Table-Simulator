Imports System
Imports System.Collections.Generic
Imports Microsoft.VisualBasic

Namespace TTGen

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
                If t.Category = Token.Token.TokenCategory.Bool Then
                    stack.Push(t.BoolVal)
                ElseIf t.Category = Token.Token.TokenCategory.Op Then
                    If t.ArgCount > stack.Count Then
                        Throw New Exception("The user has not input sufficient values in the expression!")
                    End If
                    Select Case t.Symbol
                        Case "+"c
                            stack.Push(stack.Pop() Or stack.Pop())
                        Case "^"c
                            stack.Push(stack.Pop() Xor stack.Pop())
                        Case "*"c
                            stack.Push(stack.Pop() And stack.Pop())
                        Case "'"c
                            stack.Push(Not stack.Pop())
                        Case Else
                            Throw New Exception("Error: Invalid operation!!")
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
                If t.Category = Token.Token.TokenCategory.Bool AndAlso t.IsVariable Then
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
End Namespace
