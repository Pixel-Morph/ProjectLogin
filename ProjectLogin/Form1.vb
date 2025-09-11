Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim username As String = TextBox1.Text
        Dim password As String = TextBox2.Text
        If (username = "admin" And password = "admin") Then
            MessageBox.Show("Login Successful!", "info", MessageBoxButtons.OK)
        Else
            MessageBox.Show("Login Error", "error", MessageBoxButtons.OK)

        End If
    End Sub
End Class
