Imports MySql.Data.MySqlClient

Public Class Admin_MAINTENANCE_LOGS_ViewDetails

    ' Public property to pass MaintenanceID from main form
    Public Property MaintenanceID As Integer = 0

    ' Form Load Event
    Private Sub Admin_MAINTENANCE_LOGS_ViewDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If MaintenanceID > 0 Then
            LoadMaintenanceData()
        Else
            MessageBox.Show("Invalid Maintenance ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End If
    End Sub

    ' Load maintenance data from database
    Private Sub LoadMaintenanceData()
        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Complex query to get all related information
                Dim query As String = "SELECT m.*, 
                    CONCAT(t.FirstName, ' ', t.LastName) AS TechnicianName,
                    t.ContactNumber AS TechnicianPhone,
                    t.Specialty AS TechnicianSpecialty,
                    CASE 
                        WHEN m.DeviceID IS NOT NULL THEN 'Electrical Device'
                        WHEN m.CameraID IS NOT NULL THEN 'Surveillance Camera'
                        ELSE 'Unknown'
                    END AS DeviceCategory,
                    CASE 
                        WHEN m.DeviceID IS NOT NULL THEN (SELECT Type FROM ElectricalDevices WHERE DeviceID = m.DeviceID)
                        WHEN m.CameraID IS NOT NULL THEN (SELECT Type FROM SurveillanceCamera WHERE CameraID = m.CameraID)
                        ELSE NULL
                    END AS DeviceType,
                    CASE 
                        WHEN m.DeviceID IS NOT NULL THEN (SELECT Brand FROM ElectricalDevices WHERE DeviceID = m.DeviceID)
                        WHEN m.CameraID IS NOT NULL THEN (SELECT Brand FROM SurveillanceCamera WHERE CameraID = m.CameraID)
                        ELSE NULL
                    END AS DeviceBrand,
                    CASE 
                        WHEN m.DeviceID IS NOT NULL THEN (SELECT Model FROM ElectricalDevices WHERE DeviceID = m.DeviceID)
                        WHEN m.CameraID IS NOT NULL THEN (SELECT Model FROM SurveillanceCamera WHERE CameraID = m.CameraID)
                        ELSE NULL
                    END AS DeviceModel,
                    CASE 
                        WHEN m.DeviceID IS NOT NULL THEN (SELECT SerialNumber FROM ElectricalDevices WHERE DeviceID = m.DeviceID)
                        WHEN m.CameraID IS NOT NULL THEN (SELECT SerialNumber FROM SurveillanceCamera WHERE CameraID = m.CameraID)
                        ELSE NULL
                    END AS DeviceSerialNumber
                    FROM MaintenanceLogs m
                    LEFT JOIN Technicians t ON m.TechnicianID = t.TechnicianID
                    WHERE m.MaintenanceID = @MaintenanceID"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MaintenanceID", MaintenanceID)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' Maintenance Information
                            lblMaintenanceID.Text = reader("MaintenanceID").ToString()
                            lblMaintenanceDate.Text = If(IsDBNull(reader("MaintenanceDate")), "N/A", Convert.ToDateTime(reader("MaintenanceDate")).ToString("MMMM dd, yyyy"))
                            lblMaintenanceType.Text = If(IsDBNull(reader("MaintenanceType")), "N/A", reader("MaintenanceType").ToString())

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

                            ' Technician Information
                            lblTechnicianName.Text = If(IsDBNull(reader("TechnicianName")), "N/A", reader("TechnicianName").ToString())
                            lblTechnicianPhone.Text = If(IsDBNull(reader("TechnicianPhone")), "N/A", reader("TechnicianPhone").ToString())
                            lblTechnicianSpecialty.Text = If(IsDBNull(reader("TechnicianSpecialty")), "N/A", reader("TechnicianSpecialty").ToString())

                            ' Device Information
                            lblDeviceType.Text = If(IsDBNull(reader("DeviceCategory")), "N/A", reader("DeviceCategory").ToString()) & " - " & If(IsDBNull(reader("DeviceType")), "N/A", reader("DeviceType").ToString())
                            lblDeviceBrand.Text = If(IsDBNull(reader("DeviceBrand")), "N/A", reader("DeviceBrand").ToString())
                            lblDeviceModel.Text = If(IsDBNull(reader("DeviceModel")), "N/A", reader("DeviceModel").ToString())
                            lblDeviceSerialNumber.Text = If(IsDBNull(reader("DeviceSerialNumber")), "N/A", reader("DeviceSerialNumber").ToString())

                            ' Additional Details
                            lblNextMaintenanceDate.Text = If(IsDBNull(reader("NextMaintenanceDate")), "N/A", Convert.ToDateTime(reader("NextMaintenanceDate")).ToString("MMMM dd, yyyy"))

                            If Not IsDBNull(reader("Duration")) Then
                                lblDuration.Text = reader("Duration").ToString() & " hours"
                            Else
                                lblDuration.Text = "N/A"
                            End If

                            If Not IsDBNull(reader("Cost")) Then
                                lblCost.Text = "₱" & Convert.ToDecimal(reader("Cost")).ToString("N2")
                            Else
                                lblCost.Text = "N/A"
                            End If

                            lblDescription.Text = If(IsDBNull(reader("Description")), "No description provided.", reader("Description").ToString())
                            lblActionsTaken.Text = If(IsDBNull(reader("ActionsTaken")), "No actions recorded.", reader("ActionsTaken").ToString())
                            lblRemarks.Text = If(IsDBNull(reader("Remarks")), "No remarks.", reader("Remarks").ToString())
                        Else
                            MessageBox.Show("Maintenance log not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

    ' Edit Button Click Event
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        ' Open Edit form
        Dim editForm As New Admin_MAINTENANCE_LOGS_Edit()
        editForm.MaintenanceID = MaintenanceID

        If editForm.ShowDialog() = DialogResult.OK Then
            ' Reload data if changes were saved
            LoadMaintenanceData()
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

End Class