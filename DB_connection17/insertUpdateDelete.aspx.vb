Public Class insertUpdateDelete
    Inherits System.Web.UI.Page
    Dim obj As New DbOperation
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If obj.saveStudentData(FirstName.Text, LastName.Text, Age.Text, Gender.Text, Major.Text, GPA.Text) = 1 Then
            MsgBox("recored added")
        Else
            MsgBox("failed to add")
        End If
    End Sub

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If obj.updateStudentGPA(stno.Text, newavg.Text) = 1 Then
            MsgBox("recored updated")
        Else
            MsgBox("failed to update")
        End If
    End Sub

    Protected Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If obj.deleteStudent(stno2.Text) = 1 Then
            MsgBox("recored deleted succesfully")
        Else
            MsgBox("failed to delete record")
        End If
    End Sub
End Class