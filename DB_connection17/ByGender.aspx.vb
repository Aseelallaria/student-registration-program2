Public Class ByGender
    Inherits System.Web.UI.Page
    Dim obj As New DbOperation
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim ds As New DataSet
        ds = obj.getAllStudentData()
        GridView1.DataSource = ds
        GridView1.DataBind()
    End Sub

    Protected Sub genderlist_SelectedIndexChanged(sender As Object, e As EventArgs) Handles genderlist.SelectedIndexChanged
        Dim ds As DataSet = obj.getAllStudentDataGender(genderlist.SelectedValue)
        GridView1.DataSource = ds
        GridView1.DataBind()
    End Sub

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim ds As DataSet = obj.getSmarterStudent2(Val(avgTextBox.Text))
        GridView2.DataSource = ds
        GridView2.DataBind()
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub
End Class