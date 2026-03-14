Public Class Site1
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub Menu1_MenuItemClick(sender As Object, e As MenuEventArgs) Handles Menu1.MenuItemClick
        If Menu1.Items(0).ChildItems(0).ChildItems(0).Selected = True Then
            MsgBox(" i am new doc")
        End If
        If Menu1.Items(0).ChildItems(1).Selected = True Then
            MsgBox(" i am save")
        End If
    End Sub
End Class