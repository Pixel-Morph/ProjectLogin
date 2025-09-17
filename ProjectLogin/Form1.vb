Imports ADODB   ' make sure you added COM reference

Public Class Form1

    Private ReadOnly connectionString As String =
        "Provider=SQLOLEDB;Data Source=DESKTOP-MLRH902\SQLEXPRESS;Initial Catalog=loginform;Integrated Security=SSPI;"

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim username As String = TextBox1.Text.Trim()
        Dim password As String = TextBox2.Text.Trim()

        If username = "" Or password = "" Then
            MessageBox.Show("Please enter username and password", 
                            "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim conn As New ADODB.Connection()
        Dim cmd As New ADODB.Command()
        Dim rs As New ADODB.Recordset()

        Try
            conn.Open(connectionString)

            cmd.ActiveConnection = conn
            cmd.CommandText = "SELECT * FROM loginform WHERE Username=? AND Password=?"
            cmd.CommandType = CommandTypeEnum.adCmdText

            cmd.Parameters.Append(cmd.CreateParameter("user", DataTypeEnum.adVarChar, ParameterDirectionEnum.adParamInput, 50, username))
            cmd.Parameters.Append(cmd.CreateParameter("pass", DataTypeEnum.adVarChar, ParameterDirectionEnum.adParamInput, 50, password))

            rs = cmd.Execute()

            If Not rs.EOF Then
                MessageBox.Show("Login Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Show Dashboard
                Dim dash As New Form2()
                dash.Show()
                Me.Hide()

            Else
                MessageBox.Show("Invalid Username or Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            rs.Close()
            conn.Close()

        Catch ex As Exception
            MessageBox.Show("Database Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Show password
    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        TextBox2.UseSystemPasswordChar = Not CheckBox1.Checked
    End Sub

    ' Cancel button
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If MessageBox.Show("Are you sure you want to exit?", "Confirm Exit",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

End Class
