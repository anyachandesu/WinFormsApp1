Imports MySql.Data.MySqlClient

Public Class Admin_MAINTENANCE_LOGS_Add

    ' Form Load Event
    Private Sub Admin_MAINTENANCE_LOGS_Add_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set default values
        txtMaintenanceID.Text = "Auto-Generated"
        dtpMaintenanceDate.Value = DateTime.Now
        dtpNextMaintenanceDate.Value = DateTime.Now.AddMonths(3)

        ' Load Technicians
        LoadTechnicians()

        ' Set default combo box selections
        If cboStatus.Items.Count > 0 Then cboStatus.SelectedIndex = 0 ' Pending
        If cboMaintenanceType.Items.Count > 0 Then cboMaintenanceType.SelectedIndex = 0
        If cboDeviceType.Items.Count > 0 Then cboDeviceType.SelectedIndex = 0

        ' Set default values
        numDuration.Value = 1
        txtCost.Text = "0.00"

        ' Focus on first input field
        cboTechnician.Focus()
    End Sub

    ' Load Technicians into ComboBox
    Private Sub LoadTechnicians()
        Try
            cboTechnician.Items.Clear()

            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                Dim query As String = "SELECT TechnicianID, CONCAT(FirstName, ' ', LastName) AS TechnicianName FROM Technicians WHERE EmploymentStatus = 'Active' ORDER BY FirstName"

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim item As New TechnicianItem With {
                                .TechnicianID = Convert.ToInt32(reader("TechnicianID")),
                                .TechnicianName = reader("TechnicianName").ToString()
                            }
                            cboTechnician.Items.Add(item)
                        End While
                    End Using
                End Using
            End Using

            cboTechnician.DisplayMember = "TechnicianName"
            cboTechnician.ValueMember = "TechnicianID"

        Catch ex As Exception
            MessageBox.Show("Error loading technicians: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Device Type Changed - Load Devices
    Private Sub cboDeviceType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDeviceType.SelectedIndexChanged
        If cboDeviceType.SelectedItem IsNot Nothing Then
            LoadDevices(cboDeviceType.SelectedItem.ToString())
        End If
    End Sub

    ' Load Devices based on Device Type
    Private Sub LoadDevices(deviceType As String)
        Try
            cboDevice.Items.Clear()

            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                Dim query As String = ""
                If deviceType = "Electrical Device" Then
                    query = "SELECT DeviceID, CONCAT(Type, ' - ', Brand, ' ', Model) AS DeviceName FROM ElectricalDevices WHERE Status = 'Active' ORDER BY Type"
                ElseIf deviceType = "Surveillance Camera" Then
                    query = "SELECT CameraID AS DeviceID, CONCAT(Type, ' - ', Brand, ' ', Model) AS DeviceName FROM SurveillanceCamera WHERE Status = 'Active' ORDER BY Type"
                End If

                If Not String.IsNullOrEmpty(query) Then
                    Using cmd As New MySqlCommand(query, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                Dim item As New DeviceItem With {
                                    .DeviceID = Convert.ToInt32(reader("DeviceID")),
                                    .DeviceName = reader("DeviceName").ToString()
                                }
                                cboDevice.Items.Add(item)
                            End While
                        End Using
                    End Using
                End If
            End Using

            cboDevice.DisplayMember = "DeviceName"
            cboDevice.ValueMember = "DeviceID"

        Catch ex As Exception
            MessageBox.Show("Error loading devices: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Save Button Click Event
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Validate required fields
        If Not ValidateForm() Then
            Return
        End If

        ' Confirm save
        If MessageBox.Show("Save this maintenance log?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Get selected items
                Dim selectedTechnician As TechnicianItem = CType(cboTechnician.SelectedItem, TechnicianItem)
                Dim selectedDevice As DeviceItem = CType(cboDevice.SelectedItem, DeviceItem)
                Dim deviceType As String = cboDeviceType.SelectedItem.ToString()

                ' Prepare INSERT query
                Dim query As String = ""
                If deviceType = "Electrical Device" Then
                    query = "INSERT INTO MaintenanceLogs (TechnicianID, DeviceID, CameraID, MaintenanceDate, MaintenanceType, Description, ActionsTaken, NextMaintenanceDate, Status, Duration, Cost, Remarks, LoggedBy, LastUpdated) VALUES (@TechnicianID, @DeviceID, NULL, @MaintenanceDate, @MaintenanceType, @Description, @ActionsTaken, @NextMaintenanceDate, @Status, @Duration, @Cost, @Remarks, 'Admin', NOW())"
                ElseIf deviceType = "Surveillance Camera" Then
                    query = "INSERT INTO MaintenanceLogs (TechnicianID, DeviceID, CameraID, MaintenanceDate, MaintenanceType, Description, ActionsTaken, NextMaintenanceDate, Status, Duration, Cost, Remarks, LoggedBy, LastUpdated) VALUES (@TechnicianID, NULL, @CameraID, @MaintenanceDate, @MaintenanceType, @Description, @ActionsTaken, @NextMaintenanceDate, @Status, @Duration, @Cost, @Remarks, 'Admin', NOW())"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    ' Add parameters
                    cmd.Parameters.AddWithValue("@TechnicianID", selectedTechnician.TechnicianID)

                    If deviceType = "Electrical Device" Then
                        cmd.Parameters.AddWithValue("@DeviceID", selectedDevice.DeviceID)
                    Else
                        cmd.Parameters.AddWithValue("@CameraID", selectedDevice.DeviceID)
                    End If

                    cmd.Parameters.AddWithValue("@MaintenanceDate", dtpMaintenanceDate.Value.Date)
                    cmd.Parameters.AddWithValue("@MaintenanceType", If(cboMaintenanceType.SelectedItem IsNot Nothing, cboMaintenanceType.SelectedItem.ToString(), DBNull.Value))
                    cmd.Parameters.AddWithValue("@Description", If(String.IsNullOrWhiteSpace(txtDescription.Text), DBNull.Value, txtDescription.Text.Trim()))
                    cmd.Parameters.AddWithValue("@ActionsTaken", If(String.IsNullOrWhiteSpace(txtActionsTaken.Text), DBNull.Value, txtActionsTaken.Text.Trim()))
                    cmd.Parameters.AddWithValue("@NextMaintenanceDate", If(dtpNextMaintenanceDate.Checked, dtpNextMaintenanceDate.Value.Date, DBNull.Value))
                    cmd.Parameters.AddWithValue("@Status", If(cboStatus.SelectedItem IsNot Nothing, cboStatus.SelectedItem.ToString(), "Pending"))
                    cmd.Parameters.AddWithValue("@Duration", If(numDuration.Value > 0, numDuration.Value, DBNull.Value))

                    ' Parse cost
                    Dim cost As Decimal
                    If Decimal.TryParse(txtCost.Text, cost) Then
                        cmd.Parameters.AddWithValue("@Cost", cost)
                    Else
                        cmd.Parameters.AddWithValue("@Cost", DBNull.Value)
                    End If

                    cmd.Parameters.AddWithValue("@Remarks", If(String.IsNullOrWhiteSpace(txtRemarks.Text), DBNull.Value, txtRemarks.Text.Trim()))

                    ' Execute
                    cmd.ExecuteNonQuery()

                    ' Success message
                    MessageBox.Show("Maintenance log added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' Close form and return to main list
                    Me.DialogResult = DialogResult.OK
                    Me.Close()
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Clear Button Click Event
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        If MessageBox.Show("Clear all fields?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            ClearForm()
        End If
    End Sub

    ' Cancel Button Click Event
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If MessageBox.Show("Cancel and discard changes?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End If
    End Sub

    ' Validate Form
    Private Function ValidateForm() As Boolean
        ' Check Technician selection
        If cboTechnician.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a technician.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboTechnician.Focus()
            Return False
        End If

        ' Check Device Type selection
        If cboDeviceType.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a device type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboDeviceType.Focus()
            Return False
        End If

        ' Check Device selection
        If cboDevice.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a device.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboDevice.Focus()
            Return False
        End If

        ' Check Maintenance Type
        If cboMaintenanceType.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a maintenance type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboMaintenanceType.Focus()
            Return False
        End If

        ' Check Status
        If cboStatus.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboStatus.Focus()
            Return False
        End If

        ' Validate Cost format
        Dim cost As Decimal
        If Not String.IsNullOrWhiteSpace(txtCost.Text) AndAlso Not Decimal.TryParse(txtCost.Text, cost) Then
            MessageBox.Show("Invalid cost format. Please enter a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCost.Focus()
            Return False
        End If

        Return True
    End Function

    ' Clear all form fields
    Private Sub ClearForm()
        If cboTechnician.Items.Count > 0 Then cboTechnician.SelectedIndex = -1
        If cboDeviceType.Items.Count > 0 Then cboDeviceType.SelectedIndex = 0
        cboDevice.Items.Clear()
        dtpMaintenanceDate.Value = DateTime.Now
        If cboMaintenanceType.Items.Count > 0 Then cboMaintenanceType.SelectedIndex = 0
        txtDescription.Clear()
        txtActionsTaken.Clear()
        dtpNextMaintenanceDate.Value = DateTime.Now.AddMonths(3)
        If cboStatus.Items.Count > 0 Then cboStatus.SelectedIndex = 0
        numDuration.Value = 1
        txtCost.Text = "0.00"
        txtRemarks.Clear()
        cboTechnician.Focus()
    End Sub

    ' Helper class for Technician ComboBox
    Public Class TechnicianItem
        Public Property TechnicianID As Integer
        Public Property TechnicianName As String

        Public Overrides Function ToString() As String
            Return TechnicianName
        End Function
    End Class

    ' Helper class for Device ComboBox
    Public Class DeviceItem
        Public Property DeviceID As Integer
        Public Property DeviceName As String

        Public Overrides Function ToString() As String
            Return DeviceName
        End Function
    End Class

    ' Format Cost on Leave
    Private Sub txtCost_Leave(sender As Object, e As EventArgs) Handles txtCost.Leave
        Dim cost As Decimal
        If Decimal.TryParse(txtCost.Text, cost) Then
            txtCost.Text = cost.ToString("N2")
        End If
    End Sub

End Class