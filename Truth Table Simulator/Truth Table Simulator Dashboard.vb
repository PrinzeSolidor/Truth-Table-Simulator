Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Simulator
    Private Sub Homebtn_Click(sender As Object, e As EventArgs) Handles Homebtn.Click
        UserControlHome1.BringToFront()
    End Sub
    Private Sub FAQsButton_Click_1(sender As Object, e As EventArgs) Handles FAQsButton.Click
        UCfaqs1.BringToFront()
    End Sub

    Private Sub Databtn_Click(sender As Object, e As EventArgs) Handles Databtn.Click
        UCdata1.BringToFront()
    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs) Handles Panel4.Paint

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Sidenav.Paint

    End Sub

    Private Sub Panel1_Paint_1(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub MyProjectsbtn_Click(sender As Object, e As EventArgs) Handles MyProjectsbtn.Click
        UCmyproject1.BringToFront()
    End Sub

    Private Sub FeedBackButton_Click(sender As Object, e As EventArgs)
        UCfeedback1.BringToFront()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub UcHome1_Load(sender As Object, e As EventArgs)

    End Sub

    Private Sub UserControlHome1_Load(sender As Object, e As EventArgs) Handles UserControlHome1.Load
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub FeedbackButton_Click_1(sender As Object, e As EventArgs) Handles FeedbackButton.Click
        UCfeedback1.BringToFront()
    End Sub

End Class
