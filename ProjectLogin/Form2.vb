Imports ADODB

Public Class Form2

    Dim conn As New ADODB.Connection
    Dim rs As New ADODB.Recordset

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Try

        '    conn.Open("Provider=SQLOLEDB;Data Source=DESKTOP-MLRH902\SQLEXPRESS;Initial Catalog=loginform;Integrated Security=True;Encrypt=True;Trust Server Certificate=True")

        '    Dim sql As String = "SELECT " &
        '                        "CAST(BarberID AS VARCHAR(10)) AS BarberID, " &
        '                        "CAST(BarberName AS VARCHAR(100)) AS BarberName, " &
        '                        "CAST(ISNULL(Rating,0) AS VARCHAR(10)) AS Rating, " &
        '                        "CAST(ISNULL(Salary,0) AS VARCHAR(20)) AS Salary, " &
        '                        "FROM dbo.Barbers"

        '    rs.Open(sql, conn, CursorTypeEnum.adOpenStatic, LockTypeEnum.adLockReadOnly)

        '    Dim dt As New DataTable()
        '    dt.Columns.Add("BarbersID", GetType(String))
        '    dt.Columns.Add("Name", GetType(String))
        '    dt.Columns.Add("Rating", GetType(String))
        '    dt.Columns.Add("Salary", GetType(String))

        '    While Not rs.EOF
        '        dt.Rows.Add(
        '           rs.Fields("BarberID").Value.ToString(),
        '           rs.Fields("BarberName").Value.ToString(),
        '           rs.Fields("Rating").Value.ToString(),
        '           rs.Fields("Salary").Value.ToString()
        '           )
        '        rs.MoveNext()
        '    End While

        '    DataGridView1.DataSource = dt

        '    rs.Close()

        'Catch ex As Exception
        '    MessageBox.Show("Database Error: " & ex.Message)
        'End Try

        Panel1.Visible = True
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = False
    End Sub

    ' Private Sub LoadBarbers()
    '  rs = New ADODB.Recordset()
    '  rs.Open("SELECT * FROM dbo.Barbers", conn, CursorTypeEnum.adOpenStatic, LockTypeEnum.adLockOptimistic)

    '  DataGridView1.Rows.Clear()

    'While Not rs.EOF
    '  DataGridView1.Rows.Add(rs.Fields("BarberID").Value, rs.Fields("BarberName").Value, rs.Fields("Rating").Value, rs.Fields("Salary").Value)
    '   rs.MoveNext()
    'End While
    ' End Sub

    'Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
    '    For Each row As DataGridViewRow In DataGridView1.Rows

    '        If row.IsNewRow Then Continue For

    '        Dim BarberID As Object = row.Cells(0).Value
    '        Dim BarberName As Object = row.Cells(1).Value
    '        Dim Rating As Object = row.Cells(2).Value
    '        Dim Salary As Object = row.Cells(3).Value

    '        If BarberID Is Nothing OrElse BarberID.ToString() = "" Then

    '            Dim sqlInsert As String = "INSERT INTO dbo.Barbers (BarberName, Rating, Salary) VALUES ('" & BarberName & "', " & Rating & ", " & Salary & ")"
    '            conn.Execute(sqlInsert)
    '        End If
    '    Next

    '    MessageBox.Show("Changes saved successfully!")
    '    LoadBarbers()
    'End Sub

    'Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
    '    If DataGridView1.CurrentRow Is Nothing Then Exit Sub
    '    Dim id As Integer = DataGridView1.CurrentRow.Cells(0).Value

    '    Dim sql As String = "DELETE FROM dbo.Barbers WHERE BarberID=" & id
    '    conn.Execute(sql)
    '    MessageBox.Show("Barber deleted succesfully!")
    '    LoadBarbers()
    'End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click, Panel1.Click
        ' Home button
        Panel1.Visible = True
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click, Panel2.Click
        ' Barbers button
        Panel1.Visible = False
        Panel2.Visible = True
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = False
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click, Panel3.Click
        ' Appointment Button
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = True
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = False
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click, Panel4.Click
        ' Services Button
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = True
        Panel5.Visible = False
        Panel6.Visible = False
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        ' Confirm logout
        If MessageBox.Show("Do you really want to logout?", "Logout",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            ' Show the login form again
            Dim loginForm As New Form1()
            loginForm.Show()

            ' Close the dashboard
            Me.Close()
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click, Panel5.Click
        ' Billing Button
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = True
        Panel6.Visible = False
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click, Panel6.Click
        ' Report Button
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = True
    End Sub
End Class