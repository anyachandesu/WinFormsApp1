Imports MySql.Data.MySqlClient

Public Class Admin_MAINTENANCE_LOGS
    Private connString As String = "server=localhost;port=3306;database=cj_solution_db;uid=root;pwd=;"

    ' Form Load
    Private Sub Admin_MAINTENANCE_LOGS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadMaintenanceLogs()
        PopulateStatusFilter()

        ' Set search textbox placeholder
        TextBox1.Text = "Search"
        TextBox1.ForeColor = Color.DimGray
    End Sub

    ' Load Maintenance Logs from Database
    Private Sub LoadMaintenanceLogs()
        Try
            DataGridView1.Rows.Clear()

            Using conn As New MySqlConnection(connString)
                conn.Open()

                Dim query As String = "SELECT m.MaintenanceID, 
                    CONCAT(t.FirstName, ' ', t.LastName) as TechnicianName,
                    m.MaintenanceDate, m.MaintenanceType, 
                    CASE 
                        WHEN m.CameraID IS NOT NULL THEN 'Surveillance Camera'
                        WHEN m.DeviceID IS NOT NULL THEN 'Electrical Device'
                        ELSE 'N/A'
                    END as DeviceType,
                    m.Status, m.Cost
                    FROM MaintenanceLogs m
                    LEFT JOIN Technicians t ON m.TechnicianID = t.TechnicianID
                    ORDER BY m.MaintenanceID DESC"

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            DataGridView1.Rows.Add(
                                reader("MaintenanceID"),
                                If(IsDBNull(reader("TechnicianName")), "N/A", reader("TechnicianName")),
                                If(IsDBNull(reader("MaintenanceDate")), "N/A", Convert.ToDateTime(reader("MaintenanceDate")).ToString("yyyy-MM-dd")),
                                If(IsDBNull(reader("MaintenanceType")), "N/A", reader("MaintenanceType")),
                                If(IsDBNull(reader("DeviceType")), "N/A", reader("DeviceType")),
                                If(IsDBNull(reader("Status")), "N/A", reader("Status")),
                                If(IsDBNull(reader("Cost")), "₱0.00", "₱" & Convert.ToDecimal(reader("Cost")).ToString("N2"))
                            )
                        End While
                    End Using
                End Using
            End Using

            Me.Text = $"Manage Maintenance Logs - Total: {DataGridView1.Rows.Count}"

        Catch ex As Exception
            MessageBox.Show("Error loading maintenance logs: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Populate Status Filter ComboBox
    Private Sub PopulateStatusFilter()
        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("All")
        ComboBox1.Items.Add("Pending")
        ComboBox1.Items.Add("In Progress")
        ComboBox1.Items.Add("Completed")
        ComboBox1.Items.Add("Cancelled")
        ComboBox1.SelectedIndex = 0
    End Sub

    ' Search/Refresh Button
    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        LoadMaintenanceLogs()
        MessageBox.Show($"Refreshed! Total maintenance logs: {DataGridView1.Rows.Count}", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
            TextBox1.ForeColor = Color.DimGray
        End If
    End Sub

    ' Search as you type
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        If TextBox1.Text <> "Search" And Not String.IsNullOrWhiteSpace(TextBox1.Text) Then
            SearchMaintenanceLogs(TextBox1.Text)
        End If
    End Sub

    ' Search Maintenance Logs
    Private Sub SearchMaintenanceLogs(searchTerm As String)
        Try
            DataGridView1.Rows.Clear()

            Using conn As New MySqlConnection(connString)
                conn.Open()

                Dim query As String = "SELECT m.MaintenanceID, 
                    CONCAT(t.FirstName, ' ', t.LastName) as TechnicianName,
                    m.MaintenanceDate, m.MaintenanceType, 
                    CASE 
                        WHEN m.CameraID IS NOT NULL THEN 'Surveillance Camera'
                        WHEN m.DeviceID IS NOT NULL THEN 'Electrical Device'
                        ELSE 'N/A'
                    END as DeviceType,
                    m.Status, m.Cost
                    FROM MaintenanceLogs m
                    LEFT JOIN Technicians t ON m.TechnicianID = t.TechnicianID
                    WHERE CONCAT(t.FirstName, ' ', t.LastName) LIKE @search 
                    OR m.MaintenanceType LIKE @search 
                    OR m.Status LIKE @search
                    OR m.Description LIKE @search
                    ORDER BY m.MaintenanceID DESC"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@search", "%" & searchTerm & "%")

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            DataGridView1.Rows.Add(
                                reader("MaintenanceID"),
                                If(IsDBNull(reader("TechnicianName")), "N/A", reader("TechnicianName")),
                                If(IsDBNull(reader("MaintenanceDate")), "N/A", Convert.ToDateTime(reader("MaintenanceDate")).ToString("yyyy-MM-dd")),
                                If(IsDBNull(reader("MaintenanceType")), "N/A", reader("MaintenanceType")),
                                If(IsDBNull(reader("DeviceType")), "N/A", reader("DeviceType")),
                                If(IsDBNull(reader("Status")), "N/A", reader("Status")),
                                If(IsDBNull(reader("Cost")), "₱0.00", "₱" & Convert.ToDecimal(reader("Cost")).ToString("N2"))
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
                    query = "SELECT m.MaintenanceID, 
                        CONCAT(t.FirstName, ' ', t.LastName) as TechnicianName,
                        m.MaintenanceDate, m.MaintenanceType, 
                        CASE 
                            WHEN m.CameraID IS NOT NULL THEN 'Surveillance Camera'
                            WHEN m.DeviceID IS NOT NULL THEN 'Electrical Device'
                            ELSE 'N/A'
                        END as DeviceType,
                        m.Status, m.Cost
                        FROM MaintenanceLogs m
                        LEFT JOIN Technicians t ON m.TechnicianID = t.TechnicianID
                        ORDER BY m.MaintenanceID DESC"
                Else
                    query = "SELECT m.MaintenanceID, 
                        CONCAT(t.FirstName, ' ', t.LastName) as TechnicianName,
                        m.MaintenanceDate, m.MaintenanceType, 
                        CASE 
                            WHEN m.CameraID IS NOT NULL THEN 'Surveillance Camera'
                            WHEN m.DeviceID IS NOT NULL THEN 'Electrical Device'
                            ELSE 'N/A'
                        END as DeviceType,
                        m.Status, m.Cost
                        FROM MaintenanceLogs m
                        LEFT JOIN Technicians t ON m.TechnicianID = t.TechnicianID
                        WHERE m.Status = @status
                        ORDER BY m.MaintenanceID DESC"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    If status <> "All" Then
                        cmd.Parameters.AddWithValue("@status", status)
                    End If

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            DataGridView1.Rows.Add(
                                reader("MaintenanceID"),
                                If(IsDBNull(reader("TechnicianName")), "N/A", reader("TechnicianName")),
                                If(IsDBNull(reader("MaintenanceDate")), "N/A", Convert.ToDateTime(reader("MaintenanceDate")).ToString("yyyy-MM-dd")),
                                If(IsDBNull(reader("MaintenanceType")), "N/A", reader("MaintenanceType")),
                                If(IsDBNull(reader("DeviceType")), "N/A", reader("DeviceType")),
                                If(IsDBNull(reader("Status")), "N/A", reader("Status")),
                                If(IsDBNull(reader("Cost")), "₱0.00", "₱" & Convert.ToDecimal(reader("Cost")).ToString("N2"))
                            )
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error filtering: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Add Button
    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles adminMaintenanceLogsAdd.Click
        Dim addForm As New Admin_MAINTENANCE_LOGS_Add()
        If addForm.ShowDialog() = DialogResult.OK Then
            LoadMaintenanceLogs()
        End If
    End Sub

    ' Edit Button
    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles addMaintenanceLogsEdit.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a maintenance log to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim maintenanceID As Integer = Convert.ToInt32(selectedRow.Cells("adminMaintenanceID").Value)

        Dim editForm As New Admin_MAINTENANCE_LOGS_Edit()
        editForm.MaintenanceID = maintenanceID

        If editForm.ShowDialog() = DialogResult.OK Then
            LoadMaintenanceLogs()
        End If
    End Sub

    ' Delete Button
    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles adminMaintenanceLogsDelete.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a maintenance log to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim maintenanceID As Integer = Convert.ToInt32(selectedRow.Cells("adminMaintenanceID").Value)

        If MessageBox.Show($"Delete maintenance log ID: {maintenanceID}?{vbCrLf}This action cannot be undone.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
            Return
        End If

        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim query As String = "DELETE FROM MaintenanceLogs WHERE MaintenanceID = @MaintenanceID"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MaintenanceID", maintenanceID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Maintenance log deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadMaintenanceLogs()

        Catch ex As MySqlException
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' View Details Button
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles adminMaintenanceLogsVIewDetails.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a maintenance log to view.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim maintenanceID As Integer = Convert.ToInt32(selectedRow.Cells("adminMaintenanceID").Value)

        Dim viewForm As New Admin_MAINTENANCE_LOGS_ViewDetails()
        viewForm.MaintenanceID = maintenanceID
        viewForm.ShowDialog()

        ' Reload in case changes were made
        LoadMaintenanceLogs()
    End Sub

    ' Navigation Buttons
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        Dim dashboard As New AdminDashboard()
        dashboard.Show()
        Me.Close()
    End Sub

    Private Sub btnClients_Click(sender As Object, e As EventArgs) Handles btnClients.Click
        Dim clientsForm As New Admin_CLIENTS()
        clientsForm.Show()
        Me.Close()
    End Sub

    Private Sub btnTechnician_Click(sender As Object, e As EventArgs) Handles btnTechnician.Click
        MessageBox.Show("Technicians module - To be implemented", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnSurveillanceCamera_Click(sender As Object, e As EventArgs) Handles btnSurveillanceCamera.Click
        MessageBox.Show("Surveillance Cameras module - To be implemented", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnElectricalDevices_Click(sender As Object, e As EventArgs) Handles btnElectricalDevices.Click
        MessageBox.Show("Electrical Devices module - To be implemented", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnInstallations_Click(sender As Object, e As EventArgs) Handles btnInstallations.Click
        Dim installationsForm As New Admin_INSTALLATIONS()
        installationsForm.Show()
        Me.Close()
    End Sub

    Private Sub btnServiceRequests_Click(sender As Object, e As EventArgs) Handles btnServiceRequests.Click
        MessageBox.Show("Service Requests module - To be implemented", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        MessageBox.Show("Reports module - To be implemented", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
        MessageBox.Show("Settings module - To be implemented", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim loginForm As New LOGIN()
            loginForm.Show()
            Me.Close()
        End If
    End Sub

End Class