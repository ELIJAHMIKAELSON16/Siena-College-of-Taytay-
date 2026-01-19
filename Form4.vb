Public Class Form4
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub TableLayoutPanel1_Paint(sender As Object, e As PaintEventArgs) Handles TableLayoutPanel1.Paint

    End Sub

    Private Sub ButtonG1_Click(sender As Object, e As EventArgs) Handles ButtonG1.Click
        SelectedGrade = "Grade 1"
        Form5.Show()
        Me.Hide()
    End Sub

    Private Sub ButtonG2_Click(sender As Object, e As EventArgs) Handles ButtonG2.Click
        SelectedGrade = "Grade 2"
        Form5.Show()
        Me.Hide()
    End Sub

    Private Sub ButtonG3_Click(sender As Object, e As EventArgs) Handles ButtonG3.Click
        SelectedGrade = "Grade 3"
        Form5.Show()
        Me.Hide()
    End Sub

    Private Sub ButtonG4_Click(sender As Object, e As EventArgs) Handles ButtonG4.Click
        SelectedGrade = "Grade 4"
        Form5.Show()
        Me.Hide()
    End Sub

    Private Sub ButtonG5_Click(sender As Object, e As EventArgs) Handles ButtonG5.Click
        SelectedGrade = "Grade 5"
        Form5.Show()
        Me.Hide()
    End Sub

    Private Sub ButtonG6_Click(sender As Object, e As EventArgs) Handles ButtonG6.Click
        SelectedGrade = "Grade 6"
        Form5.Show()
        Me.Hide()
    End Sub
End Class