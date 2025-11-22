Imports MySql.Data.MySqlClient

Public Class Admin_INSTALLATIONS_Edit

    ' Public property to pass InstallationID from main form
    Public Property InstallationID As Integer = 0

    ' Form Load Event
    Private Sub Admin_INSTALLATIONS_Edit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load Clients
        LoadClients()

        ' Load Technicians
        LoadTechnicians()

        If InstallationID > 0 Then
            LoadInstallationData()
        Else
            MessageBox.Show("Invalid Installation ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End If
    End Sub

    ' Load Clients into ComboBox
    Private Sub LoadClients()
        Try
            cboClient.Items.Clear()

            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Load ALL clients (you can add WHERE Status = 'Active' if needed)
                Dim query As String = "SELECT ClientID, CONCAT(FirstName, ' ', LastName) AS ClientName, Email, ContactNumber, City FROM Clients ORDER BY FirstName"

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim item As New ClientItem With {
                                .ClientID = Convert.ToInt32(reader("ClientID")),
                                .ClientName = reader("ClientName").ToString(),
                                .Email = If(IsDBNull(reader("Email")), "", reader("Email").ToString()),
                                .ContactNumber = If(IsDBNull(reader("ContactNumber")), "", reader("ContactNumber").ToString()),
                                .City = If(IsDBNull(reader("City")), "", reader("City").ToString())
                            }
                            cboClient.Items.Add(item)
                        End While
                    End Using
                End Using
            End Using

            cboClient.DisplayMember = "ClientName"
            cboClient.ValueMember = "ClientID"

        Catch ex As Exception
            MessageBox.Show("Error loading clients: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Load Technicians into ComboBox
    Private Sub LoadTechnicians()
        Try
            cboTechnician.Items.Clear()

            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                Dim query As String = "SELECT TechnicianID, CONCAT(FirstName, ' ', LastName) AS TechnicianName, Specialty FROM Technicians WHERE EmploymentStatus = 'Active' ORDER BY FirstName"

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim item As New TechnicianItem With {
                                .TechnicianID = Convert.ToInt32(reader("TechnicianID")),
                                .TechnicianName = reader("TechnicianName").ToString(),
                                .Specialty = If(IsDBNull(reader("Specialty")), "", reader("Specialty").ToString())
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

    ' Load installation data from database
    Private Sub LoadInstallationData()
        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                Dim query As String = "SELECT * FROM Installations WHERE InstallationID = @InstallationID"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@InstallationID", InstallationID)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' Populate form fields
                            txtInstallationID.Text = reader("InstallationID").ToString()

                            ' Set Client ComboBox
                            If Not IsDBNull(reader("ClientID")) Then
                                Dim clientID As Integer = Convert.ToInt32(reader("ClientID"))
                                For Each item As ClientItem In cboClient.Items
                                    If item.ClientID = clientID Then
                                        cboClient.SelectedItem = item
                                        Exit For
                                    End If
                                Next
                            End If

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
                            If Not IsDBNull(reader("InstallationDate")) Then
                                dtpInstallationDate.Value = Convert.ToDateTime(reader("InstallationDate"))
                            End If

                            ' Set other fields
                            txtLocation.Text = If(IsDBNull(reader("Location")), "", reader("Location").ToString())

                            ' Set Installation Type
                            If Not IsDBNull(reader("InstallationType")) Then
                                Dim installationType As String = reader("InstallationType").ToString()
                                Dim index As Integer = cboInstallationType.FindString(installationType)
                                If index >= 0 Then
                                    cboInstallationType.SelectedIndex = index
                                Else
                                    cboInstallationType.Text = installationType
                                End If
                            End If

                            ' Set Number of Devices
                            If Not IsDBNull(reader("NumberOfDevices")) Then
                                numNumberOfDevices.Value = Convert.ToInt32(reader("NumberOfDevices"))
                            End If

                            ' Set Status
                            If Not IsDBNull(reader("Status")) Then
                                Dim status As String = reader("Status").ToString()
                                Dim index As Integer = cboStatus.FindString(status)
                                If index >= 0 Then cboStatus.SelectedIndex = index
                            End If

                            ' Set Times
                            If Not IsDBNull(reader("StartTime")) Then
                                dtpStartTime.Value = Convert.ToDateTime(reader("StartTime"))
                            End If

                            If Not IsDBNull(reader("EndTime")) Then
                                dtpEndTime.Value = Convert.ToDateTime(reader("EndTime"))
                            End If

                            ' Set Total Cost
                            If Not IsDBNull(reader("TotalCost")) Then
                                txtTotalCost.Text = Convert.ToDecimal(reader("TotalCost")).ToString("N2")
                            End If

                            ' Set other text fields
                            txtWarrantyPeriod.Text = If(IsDBNull(reader("WarrantyPeriod")), "", reader("WarrantyPeriod").ToString())
                            txtAssignedTeam.Text = If(IsDBNull(reader("AssignedTeam")), "", reader("AssignedTeam").ToString())
                            txtRemarks.Text = If(IsDBNull(reader("Remarks")), "", reader("Remarks").ToString())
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

    ' Client ComboBox Selection Changed
    Private Sub cboClient_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboClient.SelectedIndexChanged
        If cboClient.SelectedItem IsNot Nothing Then
            Dim selectedClient As ClientItem = CType(cboClient.SelectedItem, ClientItem)

            ' Show client information in status bar or tooltip if available
            Me.Text = $"Edit Installation - Client: {selectedClient.ClientName}"
        End If
    End Sub

    ' Update Button Click Event
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        ' Validate required fields
        If Not ValidateForm() Then
            Return
        End If

        ' Confirm update
        If MessageBox.Show("Update this installation record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Get selected Client and Technician IDs
                Dim selectedClient As ClientItem = CType(cboClient.SelectedItem, ClientItem)
                Dim selectedTechnician As TechnicianItem = CType(cboTechnician.SelectedItem, TechnicianItem)

                ' Prepare UPDATE query
                Dim query As String = "UPDATE Installations SET ClientID = @ClientID, TechnicianID = @TechnicianID, InstallationDate = @InstallationDate, Location = @Location, InstallationType = @InstallationType, NumberOfDevices = @NumberOfDevices, Status = @Status, StartTime = @StartTime, EndTime = @EndTime, TotalCost = @TotalCost, WarrantyPeriod = @WarrantyPeriod, AssignedTeam = @AssignedTeam, Remarks = @Remarks, LastUpdated = NOW() WHERE InstallationID = @InstallationID"

                Using cmd As New MySqlCommand(query, conn)
                    ' Add parameters
                    cmd.Parameters.AddWithValue("@InstallationID", InstallationID)
                    cmd.Parameters.AddWithValue("@ClientID", selectedClient.ClientID)
                    cmd.Parameters.AddWithValue("@TechnicianID", selectedTechnician.TechnicianID)
                    cmd.Parameters.AddWithValue("@InstallationDate", dtpInstallationDate.Value.Date)
                    cmd.Parameters.AddWithValue("@Location", txtLocation.Text.Trim())
                    cmd.Parameters.AddWithValue("@InstallationType", If(cboInstallationType.SelectedItem IsNot Nothing, cboInstallationType.SelectedItem.ToString(), If(String.IsNullOrWhiteSpace(cboInstallationType.Text), DBNull.Value, cboInstallationType.Text.Trim())))
                    cmd.Parameters.AddWithValue("@NumberOfDevices", If(numNumberOfDevices.Value > 0, numNumberOfDevices.Value, DBNull.Value))
                    cmd.Parameters.AddWithValue("@Status", If(cboStatus.SelectedItem IsNot Nothing, cboStatus.SelectedItem.ToString(), "Pending"))
                    cmd.Parameters.AddWithValue("@StartTime", If(dtpStartTime.Checked, dtpStartTime.Value, DBNull.Value))
                    cmd.Parameters.AddWithValue("@EndTime", If(dtpEndTime.Checked, dtpEndTime.Value, DBNull.Value))

                    ' Parse total cost
                    Dim totalCost As Decimal
                    If Decimal.TryParse(txtTotalCost.Text, totalCost) Then
                        cmd.Parameters.AddWithValue("@TotalCost", totalCost)
                    Else
                        cmd.Parameters.AddWithValue("@TotalCost", DBNull.Value)
                    End If

                    cmd.Parameters.AddWithValue("@WarrantyPeriod", If(String.IsNullOrWhiteSpace(txtWarrantyPeriod.Text), DBNull.Value, txtWarrantyPeriod.Text.Trim()))
                    cmd.Parameters.AddWithValue("@AssignedTeam", If(String.IsNullOrWhiteSpace(txtAssignedTeam.Text), DBNull.Value, txtAssignedTeam.Text.Trim()))
                    cmd.Parameters.AddWithValue("@Remarks", If(String.IsNullOrWhiteSpace(txtRemarks.Text), DBNull.Value, txtRemarks.Text.Trim()))

                    ' Execute
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MessageBox.Show($"Installation updated successfully!" & vbCrLf & vbCrLf &
                                      $"Client: {selectedClient.ClientName}" & vbCrLf &
                                      $"Technician: {selectedTechnician.TechnicianName}",
                                      "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
        ' Check Client selection
        If cboClient.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a client.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboClient.Focus()
            Return False
        End If

        ' Check Technician selection
        If cboTechnician.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a technician.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboTechnician.Focus()
            Return False
        End If

        ' Check Location
        If String.IsNullOrWhiteSpace(txtLocation.Text) Then
            MessageBox.Show("Location is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLocation.Focus()
            Return False
        End If

        ' Check Installation Type
        If cboInstallationType.SelectedItem Is Nothing AndAlso String.IsNullOrWhiteSpace(cboInstallationType.Text) Then
            MessageBox.Show("Please select or enter an installation type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboInstallationType.Focus()
            Return False
        End If

        ' Check Status
        If cboStatus.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboStatus.Focus()
            Return False
        End If

        ' Validate Total Cost format
        Dim totalCost As Decimal
        If Not String.IsNullOrWhiteSpace(txtTotalCost.Text) AndAlso Not Decimal.TryParse(txtTotalCost.Text, totalCost) Then
            MessageBox.Show("Invalid total cost format. Please enter a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTotalCost.Focus()
            Return False
        End If

        Return True
    End Function

    ' Helper class for Client ComboBox
    Public Class ClientItem
        Public Property ClientID As Integer
        Public Property ClientName As String
        Public Property Email As String
        Public Property ContactNumber As String
        Public Property City As String

        Public Overrides Function ToString() As String
            Return ClientName
        End Function
    End Class

    ' Helper class for Technician ComboBox
    Public Class TechnicianItem
        Public Property TechnicianID As Integer
        Public Property TechnicianName As String
        Public Property Specialty As String

        Public Overrides Function ToString() As String
            Return TechnicianName
        End Function
    End Class

    ' Format Total Cost on Leave
    Private Sub txtTotalCost_Leave(sender As Object, e As EventArgs) Handles txtTotalCost.Leave
        Dim cost As Decimal
        If Decimal.TryParse(txtTotalCost.Text, cost) Then
            txtTotalCost.Text = cost.ToString("N2")
        End If
    End Sub

End Class