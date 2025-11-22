Imports MySql.Data.MySqlClient

Public Class Admin_CLIENTS
    ' Connection string
    Private connString As String = "server=localhost;port=3306;database=cj_solution_db;uid=root;pwd=;"

    ' Form Load
    Private Sub Admin_CLIENTS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadClients()
    End Sub

    ' Load Clients from Database
    Private Sub LoadClients()
        Try
            ' Clear rows
            DataGridView1.Rows.Clear()

            Using conn As New MySqlConnection(connString)
                conn.Open()

                Dim query As String = "SELECT ClientID, FirstName, LastName, ContactNumber, Email, City, Status, DateRegistered FROM Clients ORDER BY ClientID DESC"

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            DataGridView1.Rows.Add(
                                reader("ClientID"),
                                reader("FirstName"),
                                reader("LastName"),
                                If(IsDBNull(reader("ContactNumber")), "N/A", reader("ContactNumber")),
                                reader("Email"),
                                If(IsDBNull(reader("City")), "N/A", reader("City")),
                                reader("Status"),
                                Convert.ToDateTime(reader("DateRegistered")).ToString("yyyy-MM-dd HH:mm")
                            )
                        End While
                    End Using
                End Using
            End Using

            ' Update form title
            Me.Text = $"Manage Clients - Total: {DataGridView1.Rows.Count}"

        Catch ex As Exception
            MessageBox.Show("Error loading clients: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Search/Refresh Button
    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        LoadClients()
        MessageBox.Show($"Refreshed! Total clients: {DataGridView1.Rows.Count}", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Search TextBox Enter
    Private Sub TextBox1_Enter(sender As Object, e As EventArgs) Handles TextBox1.Enter
        If TextBox1.Text = "Search" Then
            TextBox1.Text = ""
            TextBox1.ForeColor = Color.Black
        End If
    End Sub

    ' Search TextBox Leave
    Private Sub TextBox1_Leave(sender As Object, e As EventArgs) Handles TextBox1.Leave
        If String.IsNullOrWhiteSpace(TextBox1.Text) Then
            TextBox1.Text = "Search"
            TextBox1.ForeColor = Color.Gray
        End If
    End Sub

    ' Search as you type
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        If TextBox1.Text <> "Search" And Not String.IsNullOrWhiteSpace(TextBox1.Text) Then
            SearchClients(TextBox1.Text)
        End If
    End Sub

    ' Search Clients
    Private Sub SearchClients(searchTerm As String)
        Try
            DataGridView1.Rows.Clear()

            Using conn As New MySqlConnection(connString)
                conn.Open()

                Dim query As String = "SELECT ClientID, FirstName, LastName, ContactNumber, Email, City, Status, DateRegistered FROM Clients WHERE FirstName LIKE @search OR LastName LIKE @search OR Email LIKE @search OR ContactNumber LIKE @search ORDER BY ClientID DESC"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@search", "%" & searchTerm & "%")

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            DataGridView1.Rows.Add(
                                reader("ClientID"),
                                reader("FirstName"),
                                reader("LastName"),
                                If(IsDBNull(reader("ContactNumber")), "N/A", reader("ContactNumber")),
                                reader("Email"),
                                If(IsDBNull(reader("City")), "N/A", reader("City")),
                                reader("Status"),
                                Convert.ToDateTime(reader("DateRegistered")).ToString("yyyy-MM-dd HH:mm")
                            )
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error searching: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Status Filter
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedItem IsNot Nothing Then
            FilterByStatus(ComboBox1.SelectedItem.ToString())
        End If
    End Sub

    Private Sub FilterByStatus(status As String)
        Try
            DataGridView1.Rows.Clear()

            Using conn As New MySqlConnection(connString)
                conn.Open()

                Dim query As String
                If status = "All" Then
                    query = "SELECT ClientID, FirstName, LastName, ContactNumber, Email, City, Status, DateRegistered FROM Clients ORDER BY ClientID DESC"
                Else
                    query = "SELECT ClientID, FirstName, LastName, ContactNumber, Email, City, Status, DateRegistered FROM Clients WHERE Status = @status ORDER BY ClientID DESC"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    If status <> "All" Then
                        cmd.Parameters.AddWithValue("@status", status)
                    End If

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            DataGridView1.Rows.Add(
                                reader("ClientID"),
                                reader("FirstName"),
                                reader("LastName"),
                                If(IsDBNull(reader("ContactNumber")), "N/A", reader("ContactNumber")),
                                reader("Email"),
                                If(IsDBNull(reader("City")), "N/A", reader("City")),
                                reader("Status"),
                                Convert.ToDateTime(reader("DateRegistered")).ToString("yyyy-MM-dd HH:mm")
                            )
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error filtering: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Dashboard Navigation
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        ' Navigate to dashboard
        MessageBox.Show("Dashboard - To be implemented", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Logout
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MessageBox.Show("Logout?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub

    ' Add Client Button
    Private Sub adminAddClient_Click(sender As Object, e As EventArgs) Handles adminAddClient.Click
        Dim addForm As New Admin_CLIENTS_Add()

        If addForm.ShowDialog() = DialogResult.OK Then
            ' Reload the client list
            LoadClients()
        End If
    End Sub

    ' Edit Client Button
    Private Sub adminEditClient_Click(sender As Object, e As EventArgs) Handles adminEditClient.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a client to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Get selected client ID
        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim clientID As Integer = Convert.ToInt32(selectedRow.Cells("adminClientID").Value)

        ' Open Edit form
        Dim editForm As New Admin_CLIENTS_Edit()
        editForm.ClientID = clientID

        If editForm.ShowDialog() = DialogResult.OK Then
            ' Reload the client list
            LoadClients()
        End If
    End Sub

    ' View Details Button
    Private Sub adminViewDetaiilsClient_Click(sender As Object, e As EventArgs) Handles adminViewDetaiilsClient.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a client to view.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Get selected client ID
        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim clientID As Integer = Convert.ToInt32(selectedRow.Cells("adminClientID").Value)

        ' Open View Details form
        Dim viewForm As New Admin_CLIENTS_ViewDetails()
        viewForm.ClientID = clientID
        viewForm.ShowDialog()

        ' Optionally reload if changes were made
        LoadClients()
    End Sub

    ' Deactivate Client Button
    Private Sub adminDeactivateClient_Click(sender As Object, e As EventArgs) Handles adminDeactivateClient.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a client to deactivate.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Get selected client ID
        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim clientID As Integer = Convert.ToInt32(selectedRow.Cells("adminClientID").Value)
        Dim clientName As String = selectedRow.Cells("adminClientFirstName").Value.ToString() & " " & selectedRow.Cells("adminClientLastName").Value.ToString()

        ' Confirm deactivation
        If MessageBox.Show("Deactivate client: " & clientName & "?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                Dim query As String = "UPDATE Clients SET Status = 'Inactive' WHERE ClientID = @ClientID"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@ClientID", clientID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Client deactivated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadClients()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class