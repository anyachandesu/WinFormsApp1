Public Class AdminDashboard


    Private Sub AdminDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        NavigationModule.SetupNavigation(Me, Panel1)
    End Sub


End Class