<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UCHome
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.EnterBtn = New System.Windows.Forms.Button()
        Me.ClrBtn = New System.Windows.Forms.Button()
        Me.btnVariableB = New System.Windows.Forms.Button()
        Me.btnVariableA = New System.Windows.Forms.Button()
        Me.btnVariableC = New System.Windows.Forms.Button()
        Me.btnVariableD = New System.Windows.Forms.Button()
        Me.btnAnd = New System.Windows.Forms.Button()
        Me.btnOr = New System.Windows.Forms.Button()
        Me.btnImplication = New System.Windows.Forms.Button()
        Me.btnBiconditional = New System.Windows.Forms.Button()
        Me.txtExpression = New System.Windows.Forms.TextBox()
        Me.OpenParen = New System.Windows.Forms.Button()
        Me.CloseParen = New System.Windows.Forms.Button()
        Me.btnNot = New System.Windows.Forms.Button()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.resultTB = New System.Windows.Forms.GroupBox()
        Me.dgvTruthTable = New System.Windows.Forms.DataGridView()
        Me.lblResult = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.panelOutput = New System.Windows.Forms.Panel()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.tbOutput = New System.Windows.Forms.TextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.cbNegateStatementB = New System.Windows.Forms.CheckBox()
        Me.cbNegateStatementA = New System.Windows.Forms.CheckBox()
        Me.btnClrStatementA = New System.Windows.Forms.Button()
        Me.btnClrStatementB = New System.Windows.Forms.Button()
        Me.rbBicon = New System.Windows.Forms.RadioButton()
        Me.rbImplication = New System.Windows.Forms.RadioButton()
        Me.rbOr = New System.Windows.Forms.RadioButton()
        Me.rbAnd = New System.Windows.Forms.RadioButton()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnGenerate = New System.Windows.Forms.Button()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.tbStatementB = New System.Windows.Forms.TextBox()
        Me.tbStatementA = New System.Windows.Forms.TextBox()
        Me.btn_save = New System.Windows.Forms.Button()
        Me.btn_clearall = New System.Windows.Forms.Button()
        Me.rbBinary = New System.Windows.Forms.RadioButton()
        Me.rbTF = New System.Windows.Forms.RadioButton()
        Me.rbBoth = New System.Windows.Forms.RadioButton()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.resultTB.SuspendLayout()
        CType(Me.dgvTruthTable, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.panelOutput.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1066, 90)
        Me.Panel1.TabIndex = 7
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Lucida Sans Unicode", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(72, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(143, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Home "
        '
        'EnterBtn
        '
        Me.EnterBtn.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.EnterBtn.BackColor = System.Drawing.Color.LightSteelBlue
        Me.EnterBtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EnterBtn.Location = New System.Drawing.Point(639, 122)
        Me.EnterBtn.Name = "EnterBtn"
        Me.EnterBtn.Size = New System.Drawing.Size(92, 52)
        Me.EnterBtn.TabIndex = 13
        Me.EnterBtn.Text = "Enter"
        Me.EnterBtn.UseVisualStyleBackColor = False
        '
        'ClrBtn
        '
        Me.ClrBtn.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.ClrBtn.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClrBtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ClrBtn.Location = New System.Drawing.Point(656, 194)
        Me.ClrBtn.Name = "ClrBtn"
        Me.ClrBtn.Size = New System.Drawing.Size(75, 136)
        Me.ClrBtn.TabIndex = 14
        Me.ClrBtn.Text = "Clear"
        Me.ClrBtn.UseVisualStyleBackColor = False
        '
        'btnVariableB
        '
        Me.btnVariableB.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnVariableB.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnVariableB.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnVariableB.Location = New System.Drawing.Point(299, 195)
        Me.btnVariableB.Name = "btnVariableB"
        Me.btnVariableB.Size = New System.Drawing.Size(111, 59)
        Me.btnVariableB.TabIndex = 15
        Me.btnVariableB.Text = "B"
        Me.btnVariableB.UseVisualStyleBackColor = False
        '
        'btnVariableA
        '
        Me.btnVariableA.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnVariableA.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnVariableA.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnVariableA.Location = New System.Drawing.Point(183, 194)
        Me.btnVariableA.Name = "btnVariableA"
        Me.btnVariableA.Size = New System.Drawing.Size(110, 60)
        Me.btnVariableA.TabIndex = 16
        Me.btnVariableA.Text = "A"
        Me.btnVariableA.UseVisualStyleBackColor = False
        '
        'btnVariableC
        '
        Me.btnVariableC.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnVariableC.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnVariableC.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnVariableC.Location = New System.Drawing.Point(416, 194)
        Me.btnVariableC.Name = "btnVariableC"
        Me.btnVariableC.Size = New System.Drawing.Size(110, 60)
        Me.btnVariableC.TabIndex = 17
        Me.btnVariableC.Text = "C"
        Me.btnVariableC.UseVisualStyleBackColor = False
        '
        'btnVariableD
        '
        Me.btnVariableD.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnVariableD.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnVariableD.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnVariableD.Location = New System.Drawing.Point(532, 194)
        Me.btnVariableD.Name = "btnVariableD"
        Me.btnVariableD.Size = New System.Drawing.Size(109, 62)
        Me.btnVariableD.TabIndex = 18
        Me.btnVariableD.Text = "D"
        Me.btnVariableD.UseVisualStyleBackColor = False
        '
        'btnAnd
        '
        Me.btnAnd.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnAnd.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnAnd.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAnd.Location = New System.Drawing.Point(181, 269)
        Me.btnAnd.Name = "btnAnd"
        Me.btnAnd.Size = New System.Drawing.Size(112, 61)
        Me.btnAnd.TabIndex = 19
        Me.btnAnd.Text = "∧"
        Me.btnAnd.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnAnd.UseVisualStyleBackColor = False
        '
        'btnOr
        '
        Me.btnOr.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnOr.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnOr.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOr.Location = New System.Drawing.Point(299, 269)
        Me.btnOr.Name = "btnOr"
        Me.btnOr.Size = New System.Drawing.Size(111, 61)
        Me.btnOr.TabIndex = 20
        Me.btnOr.Text = "∨"
        Me.btnOr.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnOr.UseVisualStyleBackColor = False
        '
        'btnImplication
        '
        Me.btnImplication.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnImplication.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnImplication.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImplication.Location = New System.Drawing.Point(416, 269)
        Me.btnImplication.Name = "btnImplication"
        Me.btnImplication.Size = New System.Drawing.Size(110, 61)
        Me.btnImplication.TabIndex = 21
        Me.btnImplication.Text = "→"
        Me.btnImplication.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnImplication.UseVisualStyleBackColor = False
        '
        'btnBiconditional
        '
        Me.btnBiconditional.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnBiconditional.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnBiconditional.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBiconditional.Location = New System.Drawing.Point(532, 269)
        Me.btnBiconditional.Name = "btnBiconditional"
        Me.btnBiconditional.Size = New System.Drawing.Size(109, 61)
        Me.btnBiconditional.TabIndex = 22
        Me.btnBiconditional.Text = "↔"
        Me.btnBiconditional.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnBiconditional.UseVisualStyleBackColor = False
        '
        'txtExpression
        '
        Me.txtExpression.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtExpression.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtExpression.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExpression.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtExpression.Location = New System.Drawing.Point(78, 122)
        Me.txtExpression.Name = "txtExpression"
        Me.txtExpression.Size = New System.Drawing.Size(528, 38)
        Me.txtExpression.TabIndex = 24
        '
        'OpenParen
        '
        Me.OpenParen.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.OpenParen.BackColor = System.Drawing.Color.LightSteelBlue
        Me.OpenParen.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OpenParen.Location = New System.Drawing.Point(79, 196)
        Me.OpenParen.Name = "OpenParen"
        Me.OpenParen.Size = New System.Drawing.Size(48, 58)
        Me.OpenParen.TabIndex = 26
        Me.OpenParen.Text = "("
        Me.OpenParen.UseVisualStyleBackColor = False
        '
        'CloseParen
        '
        Me.CloseParen.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.CloseParen.BackColor = System.Drawing.Color.LightSteelBlue
        Me.CloseParen.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CloseParen.Location = New System.Drawing.Point(129, 196)
        Me.CloseParen.Name = "CloseParen"
        Me.CloseParen.Size = New System.Drawing.Size(48, 58)
        Me.CloseParen.TabIndex = 27
        Me.CloseParen.Text = ")"
        Me.CloseParen.UseVisualStyleBackColor = False
        '
        'btnNot
        '
        Me.btnNot.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnNot.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnNot.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNot.Location = New System.Drawing.Point(79, 269)
        Me.btnNot.Name = "btnNot"
        Me.btnNot.Size = New System.Drawing.Size(96, 61)
        Me.btnNot.TabIndex = 28
        Me.btnNot.Text = "~"
        Me.btnNot.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNot.UseVisualStyleBackColor = False
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel5.Location = New System.Drawing.Point(0, 90)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(10, 722)
        Me.Panel5.TabIndex = 29
        '
        'DataGridView1
        '
        Me.DataGridView1.BackgroundColor = System.Drawing.SystemColors.Control
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridView1.Location = New System.Drawing.Point(0, 0)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(1066, 812)
        Me.DataGridView1.TabIndex = 32
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel2.Location = New System.Drawing.Point(1056, 90)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(10, 722)
        Me.Panel2.TabIndex = 33
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel4.Location = New System.Drawing.Point(10, 776)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(1046, 36)
        Me.Panel4.TabIndex = 34
        '
        'resultTB
        '
        Me.resultTB.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.resultTB.BackColor = System.Drawing.Color.LightSteelBlue
        Me.resultTB.Controls.Add(Me.dgvTruthTable)
        Me.resultTB.Controls.Add(Me.lblResult)
        Me.resultTB.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.resultTB.Location = New System.Drawing.Point(76, 357)
        Me.resultTB.Name = "resultTB"
        Me.resultTB.Size = New System.Drawing.Size(655, 400)
        Me.resultTB.TabIndex = 35
        Me.resultTB.TabStop = False
        Me.resultTB.Text = "Results:"
        '
        'dgvTruthTable
        '
        Me.dgvTruthTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTruthTable.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvTruthTable.BackgroundColor = System.Drawing.Color.LightSteelBlue
        Me.dgvTruthTable.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvTruthTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTruthTable.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvTruthTable.GridColor = System.Drawing.SystemColors.ActiveCaption
        Me.dgvTruthTable.Location = New System.Drawing.Point(3, 34)
        Me.dgvTruthTable.Name = "dgvTruthTable"
        Me.dgvTruthTable.RowHeadersVisible = False
        Me.dgvTruthTable.Size = New System.Drawing.Size(649, 363)
        Me.dgvTruthTable.StandardTab = True
        Me.dgvTruthTable.TabIndex = 1
        Me.dgvTruthTable.VirtualMode = True
        '
        'lblResult
        '
        Me.lblResult.AutoSize = True
        Me.lblResult.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblResult.Location = New System.Drawing.Point(3, 34)
        Me.lblResult.Name = "lblResult"
        Me.lblResult.Size = New System.Drawing.Size(0, 31)
        Me.lblResult.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.Control
        Me.Label2.Location = New System.Drawing.Point(75, 106)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(141, 13)
        Me.Label2.TabIndex = 25
        Me.Label2.Text = "Enter a Logical Expression..."
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupBox2.BackColor = System.Drawing.Color.LightSteelBlue
        Me.GroupBox2.Controls.Add(Me.panelOutput)
        Me.GroupBox2.Controls.Add(Me.Panel3)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(753, 122)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(276, 597)
        Me.GroupBox2.TabIndex = 36
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Logical Statements:"
        '
        'panelOutput
        '
        Me.panelOutput.Controls.Add(Me.Label12)
        Me.panelOutput.Controls.Add(Me.Label11)
        Me.panelOutput.Controls.Add(Me.tbOutput)
        Me.panelOutput.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.panelOutput.Location = New System.Drawing.Point(3, 359)
        Me.panelOutput.Name = "panelOutput"
        Me.panelOutput.Size = New System.Drawing.Size(270, 235)
        Me.panelOutput.TabIndex = 50
        '
        'Label12
        '
        Me.Label12.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(-69, -13)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(342, 15)
        Me.Label12.TabIndex = 60
        Me.Label12.Text = "-------------------------------------------------------------------"
        '
        'Label11
        '
        Me.Label11.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(3, 2)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(74, 24)
        Me.Label11.TabIndex = 59
        Me.Label11.Text = "Result:"
        '
        'tbOutput
        '
        Me.tbOutput.BackColor = System.Drawing.Color.LightSteelBlue
        Me.tbOutput.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.tbOutput.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tbOutput.Location = New System.Drawing.Point(0, 28)
        Me.tbOutput.Multiline = True
        Me.tbOutput.Name = "tbOutput"
        Me.tbOutput.ReadOnly = True
        Me.tbOutput.Size = New System.Drawing.Size(270, 207)
        Me.tbOutput.TabIndex = 0
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel3.Controls.Add(Me.cbNegateStatementB)
        Me.Panel3.Controls.Add(Me.cbNegateStatementA)
        Me.Panel3.Controls.Add(Me.btnClrStatementA)
        Me.Panel3.Controls.Add(Me.btnClrStatementB)
        Me.Panel3.Controls.Add(Me.rbBicon)
        Me.Panel3.Controls.Add(Me.rbImplication)
        Me.Panel3.Controls.Add(Me.rbOr)
        Me.Panel3.Controls.Add(Me.rbAnd)
        Me.Panel3.Controls.Add(Me.Label10)
        Me.Panel3.Controls.Add(Me.btnGenerate)
        Me.Panel3.Controls.Add(Me.Label9)
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Controls.Add(Me.tbStatementB)
        Me.Panel3.Controls.Add(Me.tbStatementA)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel3.Location = New System.Drawing.Point(3, 25)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(270, 569)
        Me.Panel3.TabIndex = 49
        '
        'cbNegateStatementB
        '
        Me.cbNegateStatementB.AutoSize = True
        Me.cbNegateStatementB.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbNegateStatementB.Location = New System.Drawing.Point(21, 155)
        Me.cbNegateStatementB.Name = "cbNegateStatementB"
        Me.cbNegateStatementB.Size = New System.Drawing.Size(146, 20)
        Me.cbNegateStatementB.TabIndex = 58
        Me.cbNegateStatementB.Text = "Negate Statement B"
        Me.cbNegateStatementB.UseVisualStyleBackColor = True
        '
        'cbNegateStatementA
        '
        Me.cbNegateStatementA.AutoSize = True
        Me.cbNegateStatementA.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbNegateStatementA.Location = New System.Drawing.Point(20, 63)
        Me.cbNegateStatementA.Name = "cbNegateStatementA"
        Me.cbNegateStatementA.Size = New System.Drawing.Size(146, 20)
        Me.cbNegateStatementA.TabIndex = 57
        Me.cbNegateStatementA.Text = "Negate Statement A"
        Me.cbNegateStatementA.UseVisualStyleBackColor = True
        '
        'btnClrStatementA
        '
        Me.btnClrStatementA.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClrStatementA.ForeColor = System.Drawing.Color.Red
        Me.btnClrStatementA.Location = New System.Drawing.Point(220, 35)
        Me.btnClrStatementA.Name = "btnClrStatementA"
        Me.btnClrStatementA.Size = New System.Drawing.Size(30, 26)
        Me.btnClrStatementA.TabIndex = 56
        Me.btnClrStatementA.Text = "X"
        Me.btnClrStatementA.UseVisualStyleBackColor = True
        '
        'btnClrStatementB
        '
        Me.btnClrStatementB.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClrStatementB.ForeColor = System.Drawing.Color.Red
        Me.btnClrStatementB.Location = New System.Drawing.Point(218, 126)
        Me.btnClrStatementB.Name = "btnClrStatementB"
        Me.btnClrStatementB.Size = New System.Drawing.Size(30, 26)
        Me.btnClrStatementB.TabIndex = 55
        Me.btnClrStatementB.Text = "X"
        Me.btnClrStatementB.UseVisualStyleBackColor = True
        '
        'rbBicon
        '
        Me.rbBicon.AutoSize = True
        Me.rbBicon.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbBicon.Location = New System.Drawing.Point(146, 252)
        Me.rbBicon.Name = "rbBicon"
        Me.rbBicon.Size = New System.Drawing.Size(106, 20)
        Me.rbBicon.TabIndex = 54
        Me.rbBicon.TabStop = True
        Me.rbBicon.Text = "Bi-conditional"
        Me.rbBicon.UseVisualStyleBackColor = True
        '
        'rbImplication
        '
        Me.rbImplication.AutoSize = True
        Me.rbImplication.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbImplication.Location = New System.Drawing.Point(146, 226)
        Me.rbImplication.Name = "rbImplication"
        Me.rbImplication.Size = New System.Drawing.Size(89, 20)
        Me.rbImplication.TabIndex = 53
        Me.rbImplication.TabStop = True
        Me.rbImplication.Text = "Implication"
        Me.rbImplication.UseVisualStyleBackColor = True
        '
        'rbOr
        '
        Me.rbOr.AutoSize = True
        Me.rbOr.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbOr.Location = New System.Drawing.Point(14, 252)
        Me.rbOr.Name = "rbOr"
        Me.rbOr.Size = New System.Drawing.Size(39, 20)
        Me.rbOr.TabIndex = 52
        Me.rbOr.TabStop = True
        Me.rbOr.Text = "Or"
        Me.rbOr.UseVisualStyleBackColor = True
        '
        'rbAnd
        '
        Me.rbAnd.AutoSize = True
        Me.rbAnd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbAnd.Location = New System.Drawing.Point(15, 226)
        Me.rbAnd.Name = "rbAnd"
        Me.rbAnd.Size = New System.Drawing.Size(49, 20)
        Me.rbAnd.TabIndex = 51
        Me.rbAnd.TabStop = True
        Me.rbAnd.Text = "And"
        Me.rbAnd.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(12, 194)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(181, 20)
        Me.Label10.TabIndex = 50
        Me.Label10.Text = "Choose an Operator: "
        '
        'btnGenerate
        '
        Me.btnGenerate.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGenerate.Location = New System.Drawing.Point(68, 289)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(132, 29)
        Me.btnGenerate.TabIndex = 49
        Me.btnGenerate.Text = "Generate"
        Me.btnGenerate.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(16, 102)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(164, 18)
        Me.Label9.TabIndex = 48
        Me.Label9.Text = "Enter a Statement B:"
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(15, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(163, 18)
        Me.Label3.TabIndex = 47
        Me.Label3.Text = "Enter a Statement A:"
        '
        'tbStatementB
        '
        Me.tbStatementB.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tbStatementB.Location = New System.Drawing.Point(18, 128)
        Me.tbStatementB.Name = "tbStatementB"
        Me.tbStatementB.Size = New System.Drawing.Size(217, 22)
        Me.tbStatementB.TabIndex = 3
        '
        'tbStatementA
        '
        Me.tbStatementA.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tbStatementA.Location = New System.Drawing.Point(18, 37)
        Me.tbStatementA.Name = "tbStatementA"
        Me.tbStatementA.Size = New System.Drawing.Size(217, 22)
        Me.tbStatementA.TabIndex = 2
        '
        'btn_save
        '
        Me.btn_save.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_save.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btn_save.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_save.Location = New System.Drawing.Point(891, 725)
        Me.btn_save.Name = "btn_save"
        Me.btn_save.Size = New System.Drawing.Size(138, 32)
        Me.btn_save.TabIndex = 37
        Me.btn_save.Text = "Save"
        Me.btn_save.UseVisualStyleBackColor = False
        '
        'btn_clearall
        '
        Me.btn_clearall.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_clearall.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btn_clearall.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_clearall.Location = New System.Drawing.Point(753, 725)
        Me.btn_clearall.Name = "btn_clearall"
        Me.btn_clearall.Size = New System.Drawing.Size(132, 32)
        Me.btn_clearall.TabIndex = 38
        Me.btn_clearall.Text = "Clear All"
        Me.btn_clearall.UseVisualStyleBackColor = False
        '
        'rbBinary
        '
        Me.rbBinary.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.rbBinary.AutoSize = True
        Me.rbBinary.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.rbBinary.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbBinary.Location = New System.Drawing.Point(78, 166)
        Me.rbBinary.Name = "rbBinary"
        Me.rbBinary.Size = New System.Drawing.Size(97, 20)
        Me.rbBinary.TabIndex = 39
        Me.rbBinary.TabStop = True
        Me.rbBinary.Text = "Binary Form"
        Me.rbBinary.UseVisualStyleBackColor = False
        '
        'rbTF
        '
        Me.rbTF.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.rbTF.AutoSize = True
        Me.rbTF.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.rbTF.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbTF.Location = New System.Drawing.Point(181, 166)
        Me.rbTF.Name = "rbTF"
        Me.rbTF.Size = New System.Drawing.Size(97, 20)
        Me.rbTF.TabIndex = 40
        Me.rbTF.TabStop = True
        Me.rbTF.Text = "True / False"
        Me.rbTF.UseVisualStyleBackColor = False
        '
        'rbBoth
        '
        Me.rbBoth.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.rbBoth.AutoSize = True
        Me.rbBoth.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.rbBoth.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbBoth.Location = New System.Drawing.Point(284, 166)
        Me.rbBoth.Name = "rbBoth"
        Me.rbBoth.Size = New System.Drawing.Size(52, 20)
        Me.rbBoth.TabIndex = 41
        Me.rbBoth.TabStop = True
        Me.rbBoth.Text = "Both"
        Me.rbBoth.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label4.Location = New System.Drawing.Point(87, 309)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(78, 13)
        Me.Label4.TabIndex = 43
        Me.Label4.Text = "Negation / Not"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label5.Location = New System.Drawing.Point(191, 308)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(93, 13)
        Me.Label5.TabIndex = 43
        Me.Label5.Text = "Conjunction / And"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label6.Location = New System.Drawing.Point(313, 309)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(81, 13)
        Me.Label6.TabIndex = 44
        Me.Label6.Text = "Disjunction / Or"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label7.Location = New System.Drawing.Point(441, 309)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(57, 13)
        Me.Label7.TabIndex = 45
        Me.Label7.Text = "Implication"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label8.Location = New System.Drawing.Point(552, 309)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(70, 13)
        Me.Label8.TabIndex = 46
        Me.Label8.Text = "Bi-conditional"
        '
        'UCHome
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.rbBoth)
        Me.Controls.Add(Me.rbTF)
        Me.Controls.Add(Me.rbBinary)
        Me.Controls.Add(Me.btn_save)
        Me.Controls.Add(Me.btn_clearall)
        Me.Controls.Add(Me.btnImplication)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.resultTB)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.btnNot)
        Me.Controls.Add(Me.CloseParen)
        Me.Controls.Add(Me.OpenParen)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtExpression)
        Me.Controls.Add(Me.btnBiconditional)
        Me.Controls.Add(Me.btnOr)
        Me.Controls.Add(Me.btnAnd)
        Me.Controls.Add(Me.btnVariableD)
        Me.Controls.Add(Me.btnVariableC)
        Me.Controls.Add(Me.btnVariableA)
        Me.Controls.Add(Me.btnVariableB)
        Me.Controls.Add(Me.ClrBtn)
        Me.Controls.Add(Me.EnterBtn)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.DataGridView1)
        Me.Name = "UCHome"
        Me.Size = New System.Drawing.Size(1066, 812)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.resultTB.ResumeLayout(False)
        Me.resultTB.PerformLayout()
        CType(Me.dgvTruthTable, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.panelOutput.ResumeLayout(False)
        Me.panelOutput.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents EnterBtn As Button
    Friend WithEvents ClrBtn As Button
    Friend WithEvents btnVariableB As Button
    Friend WithEvents btnVariableA As Button
    Friend WithEvents btnVariableC As Button
    Friend WithEvents btnVariableD As Button
    Friend WithEvents btnAnd As Button
    Friend WithEvents btnOr As Button
    Friend WithEvents btnImplication As Button
    Friend WithEvents btnBiconditional As Button
    Friend WithEvents txtExpression As TextBox
    Friend WithEvents OpenParen As Button
    Friend WithEvents CloseParen As Button
    Friend WithEvents btnNot As Button
    Friend WithEvents Panel5 As Panel
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents resultTB As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btn_save As Button
    Friend WithEvents btn_clearall As Button
    Friend WithEvents lblResult As Label
    Friend WithEvents dgvTruthTable As DataGridView
    Friend WithEvents rbBinary As RadioButton
    Friend WithEvents rbTF As RadioButton
    Friend WithEvents rbBoth As RadioButton
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents tbStatementA As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents tbStatementB As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents rbBicon As RadioButton
    Friend WithEvents rbImplication As RadioButton
    Friend WithEvents rbOr As RadioButton
    Friend WithEvents rbAnd As RadioButton
    Friend WithEvents Label10 As Label
    Friend WithEvents btnGenerate As Button
    Friend WithEvents btnClrStatementA As Button
    Friend WithEvents btnClrStatementB As Button
    Friend WithEvents panelOutput As Panel
    Friend WithEvents cbNegateStatementB As CheckBox
    Friend WithEvents cbNegateStatementA As CheckBox
    Friend WithEvents Label11 As Label
    Friend WithEvents tbOutput As TextBox
    Friend WithEvents Label12 As Label
End Class
