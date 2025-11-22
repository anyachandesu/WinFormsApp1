Imports MySql.Data.MySqlClient

Public Class Admin_INSTALLATIONS_ViewDetails

    ' Public property to pass InstallationID from main form
    Public Property InstallationID As Integer = 0

    ' Form Load Event
    Private Sub Admin_INSTALLATIONS_ViewDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If InstallationID > 0 Then
            LoadInstallationData()
            LoadInstalledDevices()
            LoadMaintenanceHistory()
        Else
            MessageBox.Show("Invalid Installation ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End If
    End Sub

    ' Load installation data from database
    Private Sub LoadInstallationData()
        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Query with JOIN to get Client and Technician information
                Dim query As String = "SELECT i.*, 
                    CONCAT(c.FirstName, ' ', c.LastName) AS ClientName,
                    c.ContactNumber AS ClientPhone,
                    c.Email AS ClientEmail,
                    c.City AS ClientCity,
                    CONCAT(t.FirstName, ' ', t.LastName) AS TechnicianName,
                    t.ContactNumber AS TechnicianPhone,
                    t.Specialty AS TechnicianSpecialty
                    FROM Installations i
                    LEFT JOIN Clients c ON i.ClientID = c.ClientID
                    LEFT JOIN Technicians t ON i.TechnicianID = t.TechnicianID
                    WHERE i.InstallationID = @InstallationID"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@InstallationID", InstallationID)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' Installation Information
                            lblInstallationID.Text = reader("InstallationID").ToString()
                            lblInstallationDate.Text = If(IsDBNull(reader("InstallationDate")), "N/A", Convert.ToDateTime(reader("InstallationDate")).ToString("MMMM dd, yyyy"))
                            lblLocation.Text = If(IsDBNull(reader("Location")), "N/A", reader("Location").ToString())
                            lblInstallationType.Text = If(IsDBNull(reader("InstallationType")), "N/A", reader("InstallationType").ToString())

                            ' Status with color
                            If Not IsDBNull(reader("Status")) Then
                                Dim status As String = reader("Status").ToString()
                                lblStatus.Text = status
                                Select Case status.ToLower()
                                    Case "completed"
                                        lblStatus.ForeColor = Color.Green
                                    Case "in progress"
                                        lblStatus.ForeColor = Color.Blue
                                    Case "pending"
                                        lblStatus.ForeColor = Color.Orange
                                    Case "cancelled"
                                        lblStatus.ForeColor = Color.Red
                                    Case Else
                                        lblStatus.ForeColor = Color.Gray
                                End Select
                            Else
                                lblStatus.Text = "N/A"
                                lblStatus.ForeColor = Color.Gray
                            End If

                            ' Client Information
                            lblClientName.Text = If(IsDBNull(reader("ClientName")), "N/A", reader("ClientName").ToString())
                            lblClientPhone.Text = If(IsDBNull(reader("ClientPhone")), "N/A", reader("ClientPhone").ToString())
                            lblClientEmail.Text = If(IsDBNull(reader("ClientEmail")), "N/A", reader("ClientEmail").ToString())
                            lblClientCity.Text = If(IsDBNull(reader("ClientCity")), "N/A", reader("ClientCity").ToString())

                            ' Technician Information
                            lblTechnicianName.Text = If(IsDBNull(reader("TechnicianName")), "N/A", reader("TechnicianName").ToString())
                            lblTechnicianPhone.Text = If(IsDBNull(reader("TechnicianPhone")), "N/A", reader("TechnicianPhone").ToString())
                            lblTechnicianSpecialty.Text = If(IsDBNull(reader("TechnicianSpecialty")), "N/A", reader("TechnicianSpecialty").ToString())

                            ' Additional Details
                            lblNumberOfDevices.Text = If(IsDBNull(reader("NumberOfDevices")), "0", reader("NumberOfDevices").ToString())
                            lblStartTime.Text = If(IsDBNull(reader("StartTime")), "N/A", Convert.ToDateTime(reader("StartTime")).ToString("MMMM dd, yyyy hh:mm tt"))
                            lblEndTime.Text = If(IsDBNull(reader("EndTime")), "N/A", Convert.ToDateTime(reader("EndTime")).ToString("MMMM dd, yyyy hh:mm tt"))

                            ' Total Cost
                            If Not IsDBNull(reader("TotalCost")) Then
                                lblTotalCost.Text = "₱" & Convert.ToDecimal(reader("TotalCost")).ToString("N2")
                            Else
                                lblTotalCost.Text = "N/A"
                            End If

                            lblWarrantyPeriod.Text = If(IsDBNull(reader("WarrantyPeriod")), "N/A", reader("WarrantyPeriod").ToString())
                            lblAssignedTeam.Text = If(IsDBNull(reader("AssignedTeam")), "N/A", reader("AssignedTeam").ToString())
                            lblRemarks.Text = If(IsDBNull(reader("Remarks")), "No remarks.", reader("Remarks").ToString())
                        Else
                            MessageBox.Show("Installation not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Me.Close()
                        End If
                    End Using
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub

    ' Load installed devices (both Electrical Devices and Surveillance Cameras)
    Private Sub LoadInstalledDevices()
        Try
            DataGridView1.Rows.Clear()

            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Load Electrical Devices
                Dim queryElectrical As String = "SELECT DeviceID, Type, Brand, Model, SerialNumber FROM ElectricalDevices WHERE InstallationID = @InstallationID"

                Using cmd As New MySqlCommand(queryElectrical, conn)
                    cmd.Parameters.AddWithValue("@InstallationID", InstallationID)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            DataGridView1.Rows.Add(
                                reader("DeviceID").ToString(),
                                "Electrical - " & If(IsDBNull(reader("Type")), "N/A", reader("Type").ToString()),
                                If(IsDBNull(reader("Brand")), "N/A", reader("Brand").ToString()),
                                If(IsDBNull(reader("Model")), "N/A", reader("Model").ToString()),
                                If(IsDBNull(reader("SerialNumber")), "N/A", reader("SerialNumber").ToString())
                            )
                        End While
                    End Using
                End Using

                ' Load Surveillance Cameras
                Dim queryCameras As String = "SELECT CameraID, Type, Brand, Model, SerialNumber FROM SurveillanceCamera WHERE InstallationID = @InstallationID"

                Using cmd As New MySqlCommand(queryCameras, conn)
                    cmd.Parameters.AddWithValue("@InstallationID", InstallationID)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            DataGridView1.Rows.Add(
                                reader("CameraID").ToString(),
                                "Camera - " & If(IsDBNull(reader("Type")), "N/A", reader("Type").ToString()),
                                If(IsDBNull(reader("Brand")), "N/A", reader("Brand").ToString()),
                                If(IsDBNull(reader("Model")), "N/A", reader("Model").ToString()),
                                If(IsDBNull(reader("SerialNumber")), "N/A", reader("SerialNumber").ToString())
                            )
                        End While
                    End Using
                End Using
            End Using

            ' Show message if no devices found
            If DataGridView1.Rows.Count = 0 Then
                ' Optional: Add a message row
                ' DataGridView1.Rows.Add("", "No devices installed", "", "", "")
            End If

        Catch ex As MySqlException
            MessageBox.Show("Error loading devices: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Load maintenance history for this installation
    Private Sub LoadMaintenanceHistory()
        Try
            DataGridView2.Rows.Clear()

            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Query maintenance logs related to devices from this installation
                Dim query As String = "SELECT DISTINCT m.MaintenanceID, m.MaintenanceDate, m.MaintenanceType, m.Status
                    FROM MaintenanceLogs m
                    WHERE (m.DeviceID IN (SELECT DeviceID FROM ElectricalDevices WHERE InstallationID = @InstallationID)
                    OR m.CameraID IN (SELECT CameraID FROM SurveillanceCamera WHERE InstallationID = @InstallationID))
                    ORDER BY m.MaintenanceDate DESC"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@InstallationID", InstallationID)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            DataGridView2.Rows.Add(
                                reader("MaintenanceID").ToString(),
                                If(IsDBNull(reader("MaintenanceDate")), "N/A", Convert.ToDateTime(reader("MaintenanceDate")).ToString("yyyy-MM-dd")),
                                If(IsDBNull(reader("MaintenanceType")), "N/A", reader("MaintenanceType").ToString()),
                                If(IsDBNull(reader("Status")), "N/A", reader("Status").ToString())
                            )
                        End While
                    End Using
                End Using
            End Using

            ' Show message if no maintenance records found
            If DataGridView2.Rows.Count = 0 Then
                ' Optional: Add a message row
                ' DataGridView2.Rows.Add("", "No maintenance records", "", "")
            End If

        Catch ex As MySqlException
            MessageBox.Show("Error loading maintenance history: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Edit Button Click Event
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        ' Open Edit form
        Dim editForm As New Admin_INSTALLATIONS_Edit()
        editForm.InstallationID = InstallationID

        If editForm.ShowDialog() = DialogResult.OK Then
            ' Reload data if changes were saved
            LoadInstallationData()
            LoadInstalledDevices()
            LoadMaintenanceHistory()
        End If
    End Sub

    ' Close Button Click Event
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    ' Print Button Click Event
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        ' TODO: Implement print functionality
        MessageBox.Show("Print functionality - To be implemented", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' View Maintenance Button Click Event
    Private Sub btnViewMaintenance_Click(sender As Object, e As EventArgs) Handles btnViewMaintenance.Click
        ' TODO: Open Maintenance Logs form
        MessageBox.Show("View Maintenance Logs - To be implemented", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class