<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Simulator
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Simulator))
        Me.Sidenav = New System.Windows.Forms.Panel()
        Me.FeedbackButton = New System.Windows.Forms.Button()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Databtn = New System.Windows.Forms.Button()
        Me.FAQsButton = New System.Windows.Forms.Button()
        Me.MyProjectsbtn = New System.Windows.Forms.Button()
        Me.Homebtn = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Logopanel = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.UserControlHome1 = New Truth_Table_Simulator.UCHome()
        Me.UCmyproject1 = New Truth_Table_Simulator.UCmyproject()
        Me.UCfeedback1 = New Truth_Table_Simulator.UCfeedback()
        Me.UCfaqs1 = New Truth_Table_Simulator.UCfaqs()
        Me.UCdata1 = New Truth_Table_Simulator.UCdata()
        Me.Sidenav.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Sidenav
        '
        Me.Sidenav.AutoSize = True
        Me.Sidenav.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Sidenav.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.Sidenav.Controls.Add(Me.FeedbackButton)
        Me.Sidenav.Controls.Add(Me.Panel4)
        Me.Sidenav.Controls.Add(Me.Databtn)
        Me.Sidenav.Controls.Add(Me.FAQsButton)
        Me.Sidenav.Controls.Add(Me.MyProjectsbtn)
        Me.Sidenav.Controls.Add(Me.Homebtn)
        Me.Sidenav.Controls.Add(Me.Panel2)
        Me.Sidenav.Dock = System.Windows.Forms.DockStyle.Left
        Me.Sidenav.Location = New System.Drawing.Point(0, 0)
        Me.Sidenav.Name = "Sidenav"
        Me.Sidenav.Size = New System.Drawing.Size(290, 813)
        Me.Sidenav.TabIndex = 0
        '
        'FeedbackButton
        '
        Me.FeedbackButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.FeedbackButton.AutoSize = True
        Me.FeedbackButton.BackColor = System.Drawing.Color.Transparent
        Me.FeedbackButton.FlatAppearance.BorderSize = 0
        Me.FeedbackButton.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.FeedbackButton.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.FeedbackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.FeedbackButton.Font = New System.Drawing.Font("Calibri", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FeedbackButton.ForeColor = System.Drawing.Color.White
        Me.FeedbackButton.Location = New System.Drawing.Point(-3, 657)
        Me.FeedbackButton.Name = "FeedbackButton"
        Me.FeedbackButton.Size = New System.Drawing.Size(290, 55)
        Me.FeedbackButton.TabIndex = 9
        Me.FeedbackButton.Text = "Send a Feedback"
        Me.FeedbackButton.UseVisualStyleBackColor = False
        '
        'Panel4
        '
        Me.Panel4.AutoSize = True
        Me.Panel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel4.Location = New System.Drawing.Point(0, 813)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(290, 0)
        Me.Panel4.TabIndex = 8
        Me.Panel4.Visible = False
        '
        'Databtn
        '
        Me.Databtn.AutoSize = True
        Me.Databtn.BackColor = System.Drawing.Color.Transparent
        Me.Databtn.FlatAppearance.BorderSize = 0
        Me.Databtn.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Databtn.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Databtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Databtn.Font = New System.Drawing.Font("Calibri", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Databtn.ForeColor = System.Drawing.Color.White
        Me.Databtn.Image = CType(resources.GetObject("Databtn.Image"), System.Drawing.Image)
        Me.Databtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Databtn.Location = New System.Drawing.Point(-3, 207)
        Me.Databtn.Name = "Databtn"
        Me.Databtn.Padding = New System.Windows.Forms.Padding(40, 0, 0, 0)
        Me.Databtn.Size = New System.Drawing.Size(287, 55)
        Me.Databtn.TabIndex = 7
        Me.Databtn.Text = "  Data"
        Me.Databtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Databtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Databtn.UseVisualStyleBackColor = False
        '
        'FAQsButton
        '
        Me.FAQsButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.FAQsButton.AutoSize = True
        Me.FAQsButton.BackColor = System.Drawing.Color.Transparent
        Me.FAQsButton.FlatAppearance.BorderSize = 0
        Me.FAQsButton.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.FAQsButton.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.FAQsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.FAQsButton.Font = New System.Drawing.Font("Calibri", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FAQsButton.ForeColor = System.Drawing.Color.White
        Me.FAQsButton.Location = New System.Drawing.Point(0, 718)
        Me.FAQsButton.Name = "FAQsButton"
        Me.FAQsButton.Size = New System.Drawing.Size(284, 55)
        Me.FAQsButton.TabIndex = 5
        Me.FAQsButton.Text = "FAQs"
        Me.FAQsButton.UseVisualStyleBackColor = False
        '
        'MyProjectsbtn
        '
        Me.MyProjectsbtn.AutoSize = True
        Me.MyProjectsbtn.BackColor = System.Drawing.Color.Transparent
        Me.MyProjectsbtn.FlatAppearance.BorderSize = 0
        Me.MyProjectsbtn.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.MyProjectsbtn.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.MyProjectsbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.MyProjectsbtn.Font = New System.Drawing.Font("Calibri", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MyProjectsbtn.ForeColor = System.Drawing.Color.White
        Me.MyProjectsbtn.Image = CType(resources.GetObject("MyProjectsbtn.Image"), System.Drawing.Image)
        Me.MyProjectsbtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.MyProjectsbtn.Location = New System.Drawing.Point(-3, 268)
        Me.MyProjectsbtn.Name = "MyProjectsbtn"
        Me.MyProjectsbtn.Padding = New System.Windows.Forms.Padding(40, 0, 0, 0)
        Me.MyProjectsbtn.Size = New System.Drawing.Size(287, 55)
        Me.MyProjectsbtn.TabIndex = 4
        Me.MyProjectsbtn.Text = "  My Projects"
        Me.MyProjectsbtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.MyProjectsbtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.MyProjectsbtn.UseVisualStyleBackColor = False
        '
        'Homebtn
        '
        Me.Homebtn.AutoSize = True
        Me.Homebtn.BackColor = System.Drawing.Color.Transparent
        Me.Homebtn.FlatAppearance.BorderSize = 0
        Me.Homebtn.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Homebtn.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Homebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Homebtn.Font = New System.Drawing.Font("Calibri", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Homebtn.ForeColor = System.Drawing.Color.White
        Me.Homebtn.Image = CType(resources.GetObject("Homebtn.Image"), System.Drawing.Image)
        Me.Homebtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Homebtn.Location = New System.Drawing.Point(-3, 144)
        Me.Homebtn.Name = "Homebtn"
        Me.Homebtn.Padding = New System.Windows.Forms.Padding(40, 0, 0, 0)
        Me.Homebtn.Size = New System.Drawing.Size(287, 55)
        Me.Homebtn.TabIndex = 2
        Me.Homebtn.Text = "  Home"
        Me.Homebtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Homebtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Homebtn.UseVisualStyleBackColor = False
        '
        'Panel2
        '
        Me.Panel2.BackgroundImage = Global.Truth_Table_Simulator.My.Resources.Resources.TruthTableLogo
        Me.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.Panel2.Controls.Add(Me.Logopanel)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(290, 138)
        Me.Panel2.TabIndex = 1
        '
        'Logopanel
        '
        Me.Logopanel.AutoSize = True
        Me.Logopanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.Logopanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.Logopanel.Location = New System.Drawing.Point(0, 0)
        Me.Logopanel.Name = "Logopanel"
        Me.Logopanel.Size = New System.Drawing.Size(290, 0)
        Me.Logopanel.TabIndex = 2
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel1.Controls.Add(Me.UserControlHome1)
        Me.Panel1.Controls.Add(Me.UCmyproject1)
        Me.Panel1.Controls.Add(Me.UCfeedback1)
        Me.Panel1.Controls.Add(Me.UCfaqs1)
        Me.Panel1.Controls.Add(Me.UCdata1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(290, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1063, 813)
        Me.Panel1.TabIndex = 1
        '
        'UserControlHome1
        '
        Me.UserControlHome1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UserControlHome1.Location = New System.Drawing.Point(0, 0)
        Me.UserControlHome1.Name = "UserControlHome1"
        Me.UserControlHome1.Size = New System.Drawing.Size(1063, 813)
        Me.UserControlHome1.TabIndex = 4
        '
        'UCmyproject1
        '
        Me.UCmyproject1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.UCmyproject1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UCmyproject1.Location = New System.Drawing.Point(0, 0)
        Me.UCmyproject1.Name = "UCmyproject1"
        Me.UCmyproject1.Size = New System.Drawing.Size(1063, 813)
        Me.UCmyproject1.TabIndex = 3
        '
        'UCfeedback1
        '
        Me.UCfeedback1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.UCfeedback1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UCfeedback1.Location = New System.Drawing.Point(0, 0)
        Me.UCfeedback1.Name = "UCfeedback1"
        Me.UCfeedback1.Size = New System.Drawing.Size(1063, 813)
        Me.UCfeedback1.TabIndex = 2
        '
        'UCfaqs1
        '
        Me.UCfaqs1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.UCfaqs1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UCfaqs1.Location = New System.Drawing.Point(0, 0)
        Me.UCfaqs1.Name = "UCfaqs1"
        Me.UCfaqs1.Size = New System.Drawing.Size(1063, 813)
        Me.UCfaqs1.TabIndex = 1
        '
        'UCdata1
        '
        Me.UCdata1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.UCdata1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UCdata1.Location = New System.Drawing.Point(0, 0)
        Me.UCdata1.Name = "UCdata1"
        Me.UCdata1.Size = New System.Drawing.Size(1063, 813)
        Me.UCdata1.TabIndex = 0
        '
        'Simulator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(1353, 813)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Sidenav)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Simulator"
        Me.Text = "Truth Table Simulator"
        Me.Sidenav.ResumeLayout(False)
        Me.Sidenav.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Sidenav As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents FAQsButton As Button
    Friend WithEvents MyProjectsbtn As Button
    Friend WithEvents Homebtn As Button
    Friend WithEvents Databtn As Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Logopanel As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents UCdata1 As UCdata
    Friend WithEvents UCmyproject1 As UCmyproject
    Friend WithEvents UCfeedback1 As UCfeedback
    Friend WithEvents UCfaqs1 As UCfaqs
    Friend WithEvents UserControlHome1 As UCHome
    Friend WithEvents FeedbackButton As Button
End Class
