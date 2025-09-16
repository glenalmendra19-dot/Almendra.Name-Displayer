Public Class Form1
    Private Sub btnDisplay_Click(sender As Object, e As EventArgs) Handles btnDisplay.Click
        lblResult.Text = "Hello, " & txtName.Text & "!"
    End Sub
End Class
