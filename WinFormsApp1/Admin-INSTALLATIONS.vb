Imports MySql.Data.MySqlClient

Public Class Admin_INSTALLATIONS
    Private connString As String = "server=localhost;port=3306;database=cj_solution_db;uid=root;pwd=;"

    Private Sub Admin_INSTALLATIONS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadInstallations()
        PopulateStatusFilter()
    End Sub

    Private Sub LoadInstallations()
        Try
            DataGridView1.Rows.Clear()

            Using conn As New MySqlConnection(connString)
                conn.Open()

                Dim query As String = "SELECT i.InstallationID, i.ClientID, 
                    CONCAT(c.FirstName, ' ', c.LastName) as ClientName,
                    i.InstallationDate, i.Location, i.InstallationType, 
                    i.Status, i.TotalCost 
                    FROM Installations i 
                    LEFT JOIN Clients c ON i.ClientID = c.ClientID 
                    ORDER BY i.InstallationID DESC"

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            DataGridView1.Rows.Add(
                                reader("InstallationID"),
                                reader("ClientID"),
                                If(IsDBNull(reader("ClientName")), "N/A", reader("ClientName")),
                                If(IsDBNull(reader("InstallationDate")), "N/A", Convert.ToDateTime(reader("InstallationDate")).ToString("yyyy-MM-dd")),
                                If(IsDBNull(reader("Location")), "N/A", reader("Location")),
                                If(IsDBNull(reader("InstallationType")), "N/A", reader("InstallationType")),
                                If(IsDBNull(reader("Status")), "N/A", reader("Status")),
                                If(IsDBNull(reader("TotalCost")), "₱0.00", "₱" & Convert.ToDecimal(reader("TotalCost")).ToString("N2"))
                            )
                        End While
                    End Using
                End Using
            End Using

            Me.Text = $"Manage Installations - Total: {DataGridView1.Rows.Count}"

        Catch ex As Exception
            MessageBox.Show("Error loading installations: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PopulateStatusFilter()
        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("All")
        ComboBox1.Items.Add("Pending")
        ComboBox1.Items.Add("In Progress")
        ComboBox1.Items.Add("Completed")
        ComboBox1.Items.Add("Cancelled")
        ComboBox1.SelectedIndex = 0
    End Sub

    ' Add Button
    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Dim addForm As New Admin_INSTALLATIONS_Add()
        If addForm.ShowDialog() = DialogResult.OK Then
            LoadInstallations()
        End If
    End Sub

    ' Edit Button
    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an installation to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim installationID As Integer = Convert.ToInt32(selectedRow.Cells("adminInstallationID").Value)

        Dim editForm As New Admin_INSTALLATIONS_Edit()
        editForm.InstallationID = installationID

        If editForm.ShowDialog() = DialogResult.OK Then
            LoadInstallations()
        End If
    End Sub

    ' Delete Button
    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an installation to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim installationID As Integer = Convert.ToInt32(selectedRow.Cells("adminInstallationID").Value)

        If MessageBox.Show("Delete this installation record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim query As String = "DELETE FROM Installations WHERE InstallationID = @InstallationID"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@InstallationID", installationID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Installation deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadInstallations()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' View Details Button
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an installation to view.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim installationID As Integer = Convert.ToInt32(selectedRow.Cells("adminInstallationID").Value)

        Dim viewForm As New Admin_INSTALLATIONS_ViewDetails()
        viewForm.InstallationID = installationID
        viewForm.ShowDialog()
    End Sub

    ' Search functionality
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        If TextBox1.Text <> "Search" And Not String.IsNullOrWhiteSpace(TextBox1.Text) Then
            SearchInstallations(TextBox1.Text)
        End If
    End Sub

    Private Sub SearchInstallations(searchTerm As String)
        ' Similar to SearchClients but for installations
        ' Search by Location, Client Name, Installation Type
    End Sub

    ' Status Filter
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedItem IsNot Nothing Then
            FilterByStatus(ComboBox1.SelectedItem.ToString())
        End If
    End Sub

    Private Sub FilterByStatus(status As String)
        ' Filter installations by status
    End Sub
End Class