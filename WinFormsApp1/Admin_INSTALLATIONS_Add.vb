Imports MySql.Data.MySqlClient

Public Class Admin_INSTALLATIONS_Add

    ' Form Load Event
    Private Sub Admin_INSTALLATIONS_Add_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set default values
        txtInstallationID.Text = "Auto-Generated"
        dtpInstallationDate.Value = DateTime.Now
        dtpStartTime.Value = DateTime.Now
        dtpEndTime.Value = DateTime.Now.AddHours(2)

        ' Load Clients
        LoadClients()

        ' Load Technicians
        LoadTechnicians()

        ' Set default combo box selections
        If cboStatus.Items.Count > 0 Then cboStatus.SelectedIndex = 0 ' Pending
        If cboInstallationType.Items.Count > 0 Then cboInstallationType.SelectedIndex = 0

        ' Set default values
        numNumberOfDevices.Value = 1
        txtTotalCost.Text = "0.00"
        txtWarrantyPeriod.Text = "1 Year"

        ' Focus on first input field
        cboClient.Focus()
    End Sub

    ' Load Clients into ComboBox - UPDATED TO SHOW ALL CLIENTS
    Private Sub LoadClients()
        Try
            cboClient.Items.Clear()

            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Modified query to show ALL clients, not just Active ones
                ' You can filter by Status = 'Active' if you want only active clients
                Dim query As String = "SELECT ClientID, CONCAT(FirstName, ' ', LastName) AS ClientName, Email, ContactNumber, City FROM Clients ORDER BY FirstName"

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            ' Store ClientID and ClientName with additional info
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

            ' Show count
            MessageBox.Show($"Loaded {cboClient.Items.Count} clients successfully.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)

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
                            ' Store TechnicianID and TechnicianName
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

    ' Client ComboBox Selection Changed - Display Client Info
    Private Sub cboClient_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboClient.SelectedIndexChanged
        If cboClient.SelectedItem IsNot Nothing Then
            Dim selectedClient As ClientItem = CType(cboClient.SelectedItem, ClientItem)

            ' Display client information as feedback
            Dim clientInfo As String = $"Client: {selectedClient.ClientName}" & vbCrLf &
                                       $"Email: {selectedClient.Email}" & vbCrLf &
                                       $"Phone: {selectedClient.ContactNumber}" & vbCrLf &
                                       $"City: {selectedClient.City}"

            ' You can show this in a label or tooltip if you have one
            ' For now, we'll just update the location field with the client's city
            If String.IsNullOrWhiteSpace(txtLocation.Text) AndAlso Not String.IsNullOrWhiteSpace(selectedClient.City) Then
                txtLocation.Text = selectedClient.City
            End If
        End If
    End Sub

    ' Technician ComboBox Selection Changed - Display Technician Info
    Private Sub cboTechnician_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTechnician.SelectedIndexChanged
        If cboTechnician.SelectedItem IsNot Nothing Then
            Dim selectedTech As TechnicianItem = CType(cboTechnician.SelectedItem, TechnicianItem)

            ' If AssignedTeam field is empty, suggest technician's specialty
            If String.IsNullOrWhiteSpace(txtAssignedTeam.Text) AndAlso Not String.IsNullOrWhiteSpace(selectedTech.Specialty) Then
                txtAssignedTeam.Text = selectedTech.Specialty & " Team"
            End If
        End If
    End Sub

    ' Save Button Click Event
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Validate required fields
        If Not ValidateForm() Then
            Return
        End If

        ' Confirm save
        If MessageBox.Show("Save this installation record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Get selected Client and Technician IDs
                Dim selectedClient As ClientItem = CType(cboClient.SelectedItem, ClientItem)
                Dim selectedTechnician As TechnicianItem = CType(cboTechnician.SelectedItem, TechnicianItem)

                ' Prepare INSERT query
                Dim query As String = "INSERT INTO Installations (ClientID, TechnicianID, InstallationDate, Location, InstallationType, NumberOfDevices, Status, StartTime, EndTime, TotalCost, WarrantyPeriod, AssignedTeam, Remarks, LastUpdated) VALUES (@ClientID, @TechnicianID, @InstallationDate, @Location, @InstallationType, @NumberOfDevices, @Status, @StartTime, @EndTime, @TotalCost, @WarrantyPeriod, @AssignedTeam, @Remarks, NOW())"

                Using cmd As New MySqlCommand(query, conn)
                    ' Add parameters
                    cmd.Parameters.AddWithValue("@ClientID", selectedClient.ClientID)
                    cmd.Parameters.AddWithValue("@TechnicianID", selectedTechnician.TechnicianID)
                    cmd.Parameters.AddWithValue("@InstallationDate", dtpInstallationDate.Value.Date)
                    cmd.Parameters.AddWithValue("@Location", txtLocation.Text.Trim())
                    cmd.Parameters.AddWithValue("@InstallationType", If(cboInstallationType.SelectedItem IsNot Nothing, cboInstallationType.SelectedItem.ToString(), DBNull.Value))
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
                    cmd.ExecuteNonQuery()

                    ' Success message with client details
                    MessageBox.Show($"Installation added successfully!" & vbCrLf & vbCrLf &
                                  $"Client: {selectedClient.ClientName}" & vbCrLf &
                                  $"Technician: {selectedTechnician.TechnicianName}" & vbCrLf &
                                  $"Location: {txtLocation.Text}" & vbCrLf &
                                  $"Date: {dtpInstallationDate.Value.ToString("MMMM dd, yyyy")}",
                                  "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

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
        If cboInstallationType.SelectedItem Is Nothing Then
            MessageBox.Show("Please select an installation type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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

    ' Clear all form fields
    Private Sub ClearForm()
        If cboClient.Items.Count > 0 Then cboClient.SelectedIndex = -1
        If cboTechnician.Items.Count > 0 Then cboTechnician.SelectedIndex = -1
        dtpInstallationDate.Value = DateTime.Now
        txtLocation.Clear()
        If cboInstallationType.Items.Count > 0 Then cboInstallationType.SelectedIndex = 0
        numNumberOfDevices.Value = 1
        If cboStatus.Items.Count > 0 Then cboStatus.SelectedIndex = 0
        dtpStartTime.Value = DateTime.Now
        dtpEndTime.Value = DateTime.Now.AddHours(2)
        txtTotalCost.Text = "0.00"
        txtWarrantyPeriod.Text = "1 Year"
        txtAssignedTeam.Clear()
        txtRemarks.Clear()
        cboClient.Focus()
    End Sub

    ' Helper class for Client ComboBox - UPDATED WITH MORE FIELDS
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

    ' Helper class for Technician ComboBox - UPDATED WITH SPECIALTY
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

    ' Button to Search/Filter Clients (Optional Enhancement)
    Private Sub btnSearchClient_Click(sender As Object, e As EventArgs)
        ' You can add a search textbox and filter the client combo box
        Dim searchForm As New Form()
        searchForm.Text = "Search Client"
        searchForm.Size = New Size(400, 150)

        Dim lblSearch As New Label() With {
            .Text = "Enter Client Name:",
            .Location = New Point(20, 20),
            .AutoSize = True
        }

        Dim txtSearch As New TextBox() With {
            .Location = New Point(20, 45),
            .Width = 340
        }

        Dim btnSearch As New Button() With {
            .Text = "Search",
            .Location = New Point(150, 80),
            .DialogResult = DialogResult.OK
        }

        searchForm.Controls.Add(lblSearch)
        searchForm.Controls.Add(txtSearch)
        searchForm.Controls.Add(btnSearch)
        searchForm.AcceptButton = btnSearch

        If searchForm.ShowDialog() = DialogResult.OK Then
            ' Filter clients based on search text
            Dim searchText As String = txtSearch.Text.Trim().ToLower()

            For i As Integer = 0 To cboClient.Items.Count - 1
                Dim item As ClientItem = CType(cboClient.Items(i), ClientItem)
                If item.ClientName.ToLower().Contains(searchText) Then
                    cboClient.SelectedIndex = i
                    Exit For
                End If
            Next
        End If
    End Sub

End Class