Public Class Form5

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form2.Show()
        Me.Hide()
    End Sub

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblSchoolName.Text = "SIENA COLLEGE OF TAYTAY"
        lblName.Text = "Enrollee Name: " & FirstName & " " & LastName
        lblContact.Text = "Contact No: " & ContactNumber
        lblGrade.Text = "Grade Level: " & SelectedGrade

        Dim tuition As Integer

        Select Case SelectedGrade
            Case "Grade 1", "Grade 2"
                tuition = 56000
            Case "Grade 3", "Grade 4"
                tuition = 53000
            Case "Grade 5", "Grade 6"
                tuition = 50000
        End Select

        Dim total As Integer = tuition * 0.9

        lblTuition.Text = "Tuition Fee (10% discount applied): ₱" & total.ToString("N0")
        lblTotal.Text = ""
    End Sub

End Class
