Imports System.Data.SqlClient

Public Class DbOperation
    Dim db As New SqlConnection("Server=DESKTOP-NM0KLCN\SQLEXPRESS;Database=test; User Id=sa; Password =aseel;")
    Sub dbOpen()
        Try
            db.Open()
        Catch ex As Exception

        End Try
    End Sub
    Sub dbClose()
        Try
            db.Close()
        Catch ex As Exception

        End Try
    End Sub

    Friend Function saveStudentData(text2 As String, text3 As String, text4 As String, text5 As String, text6 As String, text7 As String) As Integer
        dbOpen()
        Try
            Dim cmd As New SqlCommand("INSERT INTO [test].[dbo].[Students] 
            VALUES (@FirstName, @LastName, @Age, @Gender, @Major, @GPA)", db)

            cmd.Parameters.AddWithValue("@FirstName", text2)
            cmd.Parameters.AddWithValue("@LastName", text3)
            cmd.Parameters.AddWithValue("@Age", text4)
            cmd.Parameters.AddWithValue("@Gender", text5)
            cmd.Parameters.AddWithValue("@Major", text6)
            cmd.Parameters.AddWithValue("@GPA", text7)

            Return cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox(ex.Message)
            Return 0
        Finally
            dbClose()
        End Try
    End Function



    Friend Function updateStudentGPA(stid As String, stgpa As String) As Integer
        dbOpen()
        Try
            Dim cmd As New SqlCommand("UPDATE [test].[dbo].[Students] SET GPA =" & stgpa & " WHERE StudentID =" & stid, db)

            Return cmd.ExecuteNonQuery()
            cmd.Prepare()
        Catch ex As Exception
            MsgBox(ex.Message)
            Return 0
        Finally
            dbClose()
        End Try
    End Function
    Friend Function deleteStudent(stid As String) As Integer
        dbOpen()
        Try
            Dim cmd As New SqlCommand("DELETE FROM [test].[dbo].[Students] WHERE StudentID =" & stid, db)

            Return cmd.ExecuteNonQuery()
            cmd.Prepare()
        Catch ex As Exception
            MsgBox(ex.Message)
            Return 0
        Finally
            dbClose()
        End Try
    End Function

    Friend Function getAllStudentData() As DataSet
        dbOpen()
        Dim ad As New SqlDataAdapter("select * from Students", db)
        Dim ds As New DataSet
        ad.Fill(ds)
        dbClose()
        Return ds
    End Function

    Friend Function getAllStudentDataGender(gnd As String) As DataSet
        dbOpen()
        Dim ad As New SqlDataAdapter("select * from Students where Gender ='" & gnd & "'", db)
            Dim ds As New DataSet
        ad.Fill(ds)
        dbClose()
        Return ds
    End Function

    Friend Function getSmarterStudent(v As Double) As DataSet
        dbOpen()
        'Dim ad As New SqlDataAdapter("select * from Students where GPA >=" & v, db) 'اول طريقة
        Dim ad As New SqlDataAdapter("select * from Students where GPA >= @v1", db) 'تاني طريقة سطر اول
        Dim ds As New DataSet
        ad.SelectCommand.Parameters.Add("@v1", SqlDbType.Decimal.Money).Value = v 'سطر ثاني
        ad.SelectCommand.Prepare() ' سطر ثالث
        ad.Fill(ds)
        dbClose()
        Return ds
    End Function
    Friend Function getSmarterStudent2(v As Double) As DataSet 'recommended and secure more
        dbOpen()
        Dim ad As New SqlDataAdapter("select * from Students where GPA >= @v1", db)
        Dim ds As New DataSet
        ad.SelectCommand.Parameters.AddWithValue("@v1", v).SqlDbType = SqlDbType.Money
        ad.SelectCommand.Prepare()
        ad.Fill(ds)
        dbClose()
        Return ds
    End Function

End Class
