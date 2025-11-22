Imports MySql.Data.MySqlClient

Public Class Admin_MAINTENANCE_LOGS_Edit

    ' Public property to pass MaintenanceID from main form
    Public Property MaintenanceID As Integer = 0

    ' Form Load Event
    Private Sub Admin_MAINTENANCE_LOGS_Edit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load Technicians
        LoadTechnicians()

        If MaintenanceID > 0 Then
            LoadMaintenanceData()
        Else
            MessageBox.Show("Invalid Maintenance ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End If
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

    ' Load maintenance data from database
    Private Sub LoadMaintenanceData()
        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                Dim query As String = "SELECT m.*, 
                    CASE 
                        WHEN m.DeviceID IS NOT NULL THEN (SELECT CONCAT('Electrical Device - ', Type, ' ', Brand, ' ', Model) FROM ElectricalDevices WHERE DeviceID = m.DeviceID)
                        WHEN m.CameraID IS NOT NULL THEN (SELECT CONCAT('Surveillance Camera - ', Type, ' ', Brand, ' ', Model) FROM SurveillanceCamera WHERE CameraID = m.CameraID)
                        ELSE 'Unknown Device'
                    END AS DeviceInfo
                    FROM MaintenanceLogs m
                    WHERE m.MaintenanceID = @MaintenanceID"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MaintenanceID", MaintenanceID)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' Populate form fields
                            txtMaintenanceID.Text = reader("MaintenanceID").ToString()

                            ' Display Device Info (read-only)
                            lblDeviceInfo.Text = If(IsDBNull(reader("DeviceInfo")), "N/A", reader("DeviceInfo").ToString())

                            ' Set Technician ComboBox
                            If Not IsDBNull(reader("TechnicianID")) Then
                                Dim technicianID As Integer = Convert.ToInt32(reader("TechnicianID"))
                                For Each item As TechnicianItem In cboTechnician.Items
                                    If item.TechnicianID = technicianID Then
                                        cboTechnician.SelectedItem = item
                                        Exit For
                                    End If
                                Next
                            End If

                            ' Set Date
                            If Not IsDBNull(reader("MaintenanceDate")) Then
                                dtpMaintenanceDate.Value = Convert.ToDateTime(reader("MaintenanceDate"))
                            End If

                            ' Set Maintenance Type
                            If Not IsDBNull(reader("MaintenanceType")) Then
                                Dim maintenanceType As String = reader("MaintenanceType").ToString()
                                Dim index As Integer = cboMaintenanceType.FindString(maintenanceType)
                                If index >= 0 Then
                                    cboMaintenanceType.SelectedIndex = index
                                Else
                                    cboMaintenanceType.Text = maintenanceType
                                End If
                            End If

                            ' Set Description
                            txtDescription.Text = If(IsDBNull(reader("Description")), "", reader("Description").ToString())

                            ' Set Actions Taken
                            txtActionsTaken.Text = If(IsDBNull(reader("ActionsTaken")), "", reader("ActionsTaken").ToString())

                            ' Set Next Maintenance Date
                            If Not IsDBNull(reader("NextMaintenanceDate")) Then
                                dtpNextMaintenanceDate.Value = Convert.ToDateTime(reader("NextMaintenanceDate"))
                            End If

                            ' Set Status
                            If Not IsDBNull(reader("Status")) Then
                                Dim status As String = reader("Status").ToString()
                                Dim index As Integer = cboStatus.FindString(status)
                                If index >= 0 Then cboStatus.SelectedIndex = index
                            End If

                            ' Set Duration
                            If Not IsDBNull(reader("Duration")) Then
                                numDuration.Value = Convert.ToInt32(reader("Duration"))
                            End If

                            ' Set Cost
                            If Not IsDBNull(reader("Cost")) Then
                                txtCost.Text = Convert.ToDecimal(reader("Cost")).ToString("N2")
                            End If

                            ' Set Remarks
                            txtRemarks.Text = If(IsDBNull(reader("Remarks")), "", reader("Remarks").ToString())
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

    ' Update Button Click Event
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        ' Validate required fields
        If Not ValidateForm() Then
            Return
        End If

        ' Confirm update
        If MessageBox.Show("Update this maintenance log?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Get selected Technician
                Dim selectedTechnician As TechnicianItem = CType(cboTechnician.SelectedItem, TechnicianItem)

                ' Prepare UPDATE query
                Dim query As String = "UPDATE MaintenanceLogs SET 
                    TechnicianID = @TechnicianID, 
                    MaintenanceDate = @MaintenanceDate, 
                    MaintenanceType = @MaintenanceType, 
                    Description = @Description, 
                    ActionsTaken = @ActionsTaken, 
                    NextMaintenanceDate = @NextMaintenanceDate, 
                    Status = @Status, 
                    Duration = @Duration, 
                    Cost = @Cost, 
                    Remarks = @Remarks, 
                    LastUpdated = NOW() 
                    WHERE MaintenanceID = @MaintenanceID"

                Using cmd As New MySqlCommand(query, conn)
                    ' Add parameters
                    cmd.Parameters.AddWithValue("@MaintenanceID", MaintenanceID)
                    cmd.Parameters.AddWithValue("@TechnicianID", selectedTechnician.TechnicianID)
                    cmd.Parameters.AddWithValue("@MaintenanceDate", dtpMaintenanceDate.Value.Date)
                    cmd.Parameters.AddWithValue("@MaintenanceType", If(cboMaintenanceType.SelectedItem IsNot Nothing, cboMaintenanceType.SelectedItem.ToString(), If(String.IsNullOrWhiteSpace(cboMaintenanceType.Text), DBNull.Value, cboMaintenanceType.Text.Trim())))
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
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MessageBox.Show("Maintenance log updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.DialogResult = DialogResult.OK
                        Me.Close()
                    Else
                        MessageBox.Show("No changes were made.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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

        ' Check Maintenance Type
        If cboMaintenanceType.SelectedItem Is Nothing AndAlso String.IsNullOrWhiteSpace(cboMaintenanceType.Text) Then
            MessageBox.Show("Please select or enter a maintenance type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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

    ' Helper class for Technician ComboBox
    Public Class TechnicianItem
        Public Property TechnicianID As Integer
        Public Property TechnicianName As String

        Public Overrides Function ToString() As String
            Return TechnicianName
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