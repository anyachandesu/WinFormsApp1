Imports MySql.Data.MySqlClient

Public Class Admin_SERVICEREQUESTS

    Private Sub Admin_SERVICEREQUESTS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadServiceRequests()
        PopulateStatusFilter()
    End Sub

    ' Load Service Requests from Database
    Private Sub LoadServiceRequests()
        Try
            DataGridView1.Rows.Clear()

            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                Dim query As String = "
                    SELECT 
                        sr.RequestID,
                        sr.ClientID,
                        CONCAT(c.FirstName, ' ', c.LastName) as ClientName,
                        sr.TechnicianID,
                        CONCAT(t.FirstName, ' ', t.LastName) as TechnicianName,
                        sr.RequestDate,
                        sr.RequestType,
                        sr.Status,
                        sr.PriorityLevel,
                        sr.ScheduledDate,
                        sr.CompletionDate
                    FROM ServiceRequests sr
                    LEFT JOIN Clients c ON sr.ClientID = c.ClientID
                    LEFT JOIN Technicians t ON sr.TechnicianID = t.TechnicianID
                    ORDER BY 
                        CASE sr.Status
                            WHEN 'Pending' THEN 1
                            WHEN 'Approved' THEN 2
                            WHEN 'In Progress' THEN 3
                            WHEN 'Completed' THEN 4
                            ELSE 5
                        END,
                        sr.RequestDate DESC"

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim rowIndex = DataGridView1.Rows.Add(
                                reader("RequestID"),
                                reader("ClientID").ToString() & " - " & If(IsDBNull(reader("ClientName")), "N/A", reader("ClientName").ToString()),
                                If(IsDBNull(reader("TechnicianID")), "Unassigned", reader("TechnicianID").ToString() & " - " & reader("TechnicianName").ToString()),
                                If(IsDBNull(reader("RequestDate")), "N/A", Convert.ToDateTime(reader("RequestDate")).ToString("yyyy-MM-dd")),
                                If(IsDBNull(reader("RequestType")), "N/A", reader("RequestType").ToString()),
                                If(IsDBNull(reader("Status")), "Pending", reader("Status").ToString()),
                                If(IsDBNull(reader("PriorityLevel")), "Normal", reader("PriorityLevel").ToString()),
                                If(IsDBNull(reader("ScheduledDate")), "Not Scheduled", Convert.ToDateTime(reader("ScheduledDate")).ToString("yyyy-MM-dd")),
                                If(IsDBNull(reader("CompletionDate")), "N/A", Convert.ToDateTime(reader("CompletionDate")).ToString("yyyy-MM-dd"))
                            )

                            ' Color code by status
                            Dim status As String = If(IsDBNull(reader("Status")), "Pending", reader("Status").ToString())
                            Select Case status.ToLower()
                                Case "pending"
                                    DataGridView1.Rows(rowIndex).DefaultCellStyle.BackColor = Color.LightYellow
                                Case "approved"
                                    DataGridView1.Rows(rowIndex).DefaultCellStyle.BackColor = Color.LightGreen
                                Case "in progress"
                                    DataGridView1.Rows(rowIndex).DefaultCellStyle.BackColor = Color.LightBlue
                                Case "completed"
                                    DataGridView1.Rows(rowIndex).DefaultCellStyle.BackColor = Color.PaleGreen
                                Case "cancelled"
                                    DataGridView1.Rows(rowIndex).DefaultCellStyle.BackColor = Color.LightCoral
                                Case "converted"
                                    DataGridView1.Rows(rowIndex).DefaultCellStyle.BackColor = Color.LightCyan
                            End Select
                        End While
                    End Using
                End Using
            End Using

            Me.Text = $"Manage Service Requests - Total: {DataGridView1.Rows.Count}"

        Catch ex As Exception
            MessageBox.Show("Error loading service requests: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Populate Status Filter ComboBox
    Private Sub PopulateStatusFilter()
        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("All")
        ComboBox1.Items.Add("Pending")
        ComboBox1.Items.Add("Approved")
        ComboBox1.Items.Add("In Progress")
        ComboBox1.Items.Add("Completed")
        ComboBox1.Items.Add("Cancelled")
        ComboBox1.Items.Add("Converted")
        ComboBox1.SelectedIndex = 0
    End Sub

    ' Button13 - Add New Request (Manual Entry)
    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles adminServiceRequestsAdd.Click
        MessageBox.Show("Service requests are typically submitted through the website." & vbCrLf & vbCrLf &
                       "To create a direct installation, use the Installations module.",
                       "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Optionally, you can open an Add form here
    End Sub

    ' Button14 - Edit Request (Update Status/Assign Technician)
    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles adminServiceRequestsEdit.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a service request to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim requestID As Integer = Convert.ToInt32(selectedRow.Cells("adminServiceRequestsRequestID").Value)

        ' Open Edit Dialog
        UpdateRequestStatus(requestID)
    End Sub

    ' Button15 - Delete Request
    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles adminServiceRequestsDelete.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a service request to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim requestID As Integer = Convert.ToInt32(selectedRow.Cells("adminServiceRequestsRequestID").Value)

        If MessageBox.Show("Delete this service request?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()
                Dim query As String = "DELETE FROM ServiceRequests WHERE RequestID = @RequestID"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@RequestID", requestID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Service request deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadServiceRequests()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Button17 - View Details
    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles adminServiceRequestsViewDetails.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a service request to view.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim requestID As Integer = Convert.ToInt32(selectedRow.Cells("adminServiceRequestsRequestID").Value)

        ShowRequestDetails(requestID)
    End Sub

    ' Button18 - Assign Technician / Convert to Installation
    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles adminServiceRequestsAssign.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a service request.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim requestID As Integer = Convert.ToInt32(selectedRow.Cells("adminServiceRequestsRequestID").Value)
        Dim requestType As String = selectedRow.Cells("adminServiceRequestsRequestType").Value.ToString()

        ' Show options
        Dim result = MessageBox.Show(
            "What would you like to do?" & vbCrLf & vbCrLf &
            "YES = Assign Technician" & vbCrLf &
            "NO = Convert to Installation" & vbCrLf &
            "CANCEL = Cancel",
            "Action", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)

        Select Case result
            Case DialogResult.Yes
                AssignTechnician(requestID)
            Case DialogResult.No
                ' Check if it's an installation request
                If requestType.ToLower().Contains("installation") Then
                    ConvertToInstallation(requestID)
                Else
                    MessageBox.Show("Only installation requests can be converted to installations." & vbCrLf &
                                  "For maintenance requests, please assign a technician.",
                                  "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
        End Select
    End Sub

    ' Show Request Details
    Private Sub ShowRequestDetails(requestID As Integer)
        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                Dim query As String = "
                    SELECT 
                        sr.*,
                        CONCAT(c.FirstName, ' ', c.LastName) as ClientName,
                        c.Email, c.ContactNumber, c.City,
                        CONCAT(t.FirstName, ' ', t.LastName) as TechnicianName
                    FROM ServiceRequests sr
                    LEFT JOIN Clients c ON sr.ClientID = c.ClientID
                    LEFT JOIN Technicians t ON sr.TechnicianID = t.TechnicianID
                    WHERE sr.RequestID = @RequestID"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@RequestID", requestID)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim details As String = ""
                            details &= "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" & vbCrLf
                            details &= "         SERVICE REQUEST DETAILS" & vbCrLf
                            details &= "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" & vbCrLf & vbCrLf
                            details &= "REQUEST ID: " & reader("RequestID").ToString() & vbCrLf
                            details &= "STATUS: " & If(IsDBNull(reader("Status")), "Pending", reader("Status").ToString()) & vbCrLf
                            details &= "PRIORITY: " & If(IsDBNull(reader("PriorityLevel")), "Normal", reader("PriorityLevel").ToString()) & vbCrLf & vbCrLf

                            details &= "━━━━ CLIENT INFORMATION ━━━━" & vbCrLf
                            details &= "CLIENT: " & If(IsDBNull(reader("ClientName")), "N/A", reader("ClientName").ToString()) & vbCrLf
                            details &= "EMAIL: " & If(IsDBNull(reader("Email")), "N/A", reader("Email").ToString()) & vbCrLf
                            details &= "PHONE: " & If(IsDBNull(reader("ContactNumber")), "N/A", reader("ContactNumber").ToString()) & vbCrLf
                            details &= "CITY: " & If(IsDBNull(reader("City")), "N/A", reader("City").ToString()) & vbCrLf & vbCrLf

                            details &= "━━━━ REQUEST INFORMATION ━━━━" & vbCrLf
                            details &= "DATE: " & If(IsDBNull(reader("RequestDate")), "N/A", Convert.ToDateTime(reader("RequestDate")).ToString("MMMM dd, yyyy hh:mm tt")) & vbCrLf
                            details &= "TYPE: " & If(IsDBNull(reader("RequestType")), "N/A", reader("RequestType").ToString()) & vbCrLf

                            If Not IsDBNull(reader("TechnicianName")) Then
                                details &= "TECHNICIAN: " & reader("TechnicianName").ToString() & vbCrLf
                            Else
                                details &= "TECHNICIAN: Not Yet Assigned" & vbCrLf
                            End If

                            If Not IsDBNull(reader("ScheduledDate")) Then
                                details &= "SCHEDULED: " & Convert.ToDateTime(reader("ScheduledDate")).ToString("MMMM dd, yyyy") & vbCrLf
                            End If

                            details &= vbCrLf & "━━━━ DESCRIPTION ━━━━" & vbCrLf
                            details &= If(IsDBNull(reader("Description")), "No description", reader("Description").ToString())

                            MessageBox.Show(details, "Service Request Details", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Update Request Status
    Private Sub UpdateRequestStatus(requestID As Integer)
        Dim statusForm As New Form()
        statusForm.Text = "Update Request Status"
        statusForm.Size = New Size(400, 200)
        statusForm.StartPosition = FormStartPosition.CenterParent

        Dim lblStatus As New Label() With {
            .Text = "Select New Status:",
            .Location = New Point(20, 20),
            .AutoSize = True
        }

        Dim cboStatus As New ComboBox() With {
            .Location = New Point(20, 45),
            .Width = 340,
            .DropDownStyle = ComboBoxStyle.DropDownList
        }
        cboStatus.Items.AddRange(New String() {"Pending", "Approved", "In Progress", "Completed", "Cancelled"})
        cboStatus.SelectedIndex = 0

        Dim btnUpdate As New Button() With {
            .Text = "Update",
            .Location = New Point(150, 100),
            .DialogResult = DialogResult.OK
        }

        statusForm.Controls.Add(lblStatus)
        statusForm.Controls.Add(cboStatus)
        statusForm.Controls.Add(btnUpdate)
        statusForm.AcceptButton = btnUpdate

        If statusForm.ShowDialog() = DialogResult.OK Then
            Dim newStatus As String = cboStatus.SelectedItem.ToString()

            Try
                Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                    conn.Open()
                    Dim query As String = "UPDATE ServiceRequests SET Status = @Status, LastUpdated = NOW() WHERE RequestID = @RequestID"
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@Status", newStatus)
                        cmd.Parameters.AddWithValue("@RequestID", requestID)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Status updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadServiceRequests()

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Assign Technician
    Private Sub AssignTechnician(requestID As Integer)
        Try
            ' Load technicians
            Dim technicians As New List(Of TechnicianItem)

            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()
                Dim query As String = "SELECT TechnicianID, CONCAT(FirstName, ' ', LastName) as Name, Specialty FROM Technicians WHERE EmploymentStatus = 'Active'"
                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            technicians.Add(New TechnicianItem With {
                                .TechnicianID = Convert.ToInt32(reader("TechnicianID")),
                                .Name = reader("Name").ToString(),
                                .Specialty = If(IsDBNull(reader("Specialty")), "", reader("Specialty").ToString())
                            })
                        End While
                    End Using
                End Using
            End Using

            If technicians.Count = 0 Then
                MessageBox.Show("No active technicians available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Show selection form
            Dim assignForm As New Form()
            assignForm.Text = "Assign Technician"
            assignForm.Size = New Size(400, 200)
            assignForm.StartPosition = FormStartPosition.CenterParent

            Dim lblTech As New Label() With {
                .Text = "Select Technician:",
                .Location = New Point(20, 20),
                .AutoSize = True
            }

            Dim cboTech As New ComboBox() With {
                .Location = New Point(20, 45),
                .Width = 340,
                .DropDownStyle = ComboBoxStyle.DropDownList,
                .DisplayMember = "Name",
                .ValueMember = "TechnicianID"
            }

            For Each tech In technicians
                cboTech.Items.Add(tech)
            Next
            cboTech.SelectedIndex = 0

            Dim btnAssign As New Button() With {
                .Text = "Assign",
                .Location = New Point(150, 100),
                .DialogResult = DialogResult.OK
            }

            assignForm.Controls.Add(lblTech)
            assignForm.Controls.Add(cboTech)
            assignForm.Controls.Add(btnAssign)
            assignForm.AcceptButton = btnAssign

            If assignForm.ShowDialog() = DialogResult.OK Then
                Dim selectedTech As TechnicianItem = CType(cboTech.SelectedItem, TechnicianItem)

                Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                    conn.Open()
                    Dim query As String = "UPDATE ServiceRequests SET TechnicianID = @TechnicianID, Status = 'Approved', LastUpdated = NOW() WHERE RequestID = @RequestID"
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@TechnicianID", selectedTech.TechnicianID)
                        cmd.Parameters.AddWithValue("@RequestID", requestID)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show($"Technician {selectedTech.Name} assigned successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadServiceRequests()
            End If

        Catch ex As Exception
            MessageBox.Show("Error assigning technician: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Convert Service Request to Installation
    Private Sub ConvertToInstallation(requestID As Integer)
        Try
            ' Check if already converted
            Dim isConverted As Boolean = False
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()
                Dim checkQuery As String = "SELECT COUNT(*) FROM Installations WHERE ServiceRequestID = @RequestID"
                Using cmd As New MySqlCommand(checkQuery, conn)
                    cmd.Parameters.AddWithValue("@RequestID", requestID)
                    isConverted = Convert.ToInt32(cmd.ExecuteScalar()) > 0
                End Using
            End Using

            If isConverted Then
                MessageBox.Show("This service request has already been converted to an installation.", "Already Converted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Confirm conversion
            If MessageBox.Show("Convert this service request to an installation project?" & vbCrLf & vbCrLf &
                             "This will create a new installation record that can be fully configured in the Installations module.",
                             "Confirm Conversion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
                Return
            End If

            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Get request details
                Dim clientID As Integer = 0
                Dim techID As Object = DBNull.Value
                Dim requestType As String = ""
                Dim description As String = ""

                Dim getQuery As String = "SELECT ClientID, TechnicianID, RequestType, Description FROM ServiceRequests WHERE RequestID = @RequestID"
                Using cmd As New MySqlCommand(getQuery, conn)
                    cmd.Parameters.AddWithValue("@RequestID", requestID)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            clientID = Convert.ToInt32(reader("ClientID"))
                            techID = If(IsDBNull(reader("TechnicianID")), DBNull.Value, reader("TechnicianID"))
                            requestType = If(IsDBNull(reader("RequestType")), "", reader("RequestType").ToString())
                            description = If(IsDBNull(reader("Description")), "", reader("Description").ToString())
                        End If
                    End Using
                End Using

                ' Create Installation
                Dim insertQuery As String = "
                    INSERT INTO Installations (
                        ServiceRequestID, ClientID, TechnicianID, InstallationDate, 
                        Location, InstallationType, Status, Remarks, LastUpdated
                    ) VALUES (
                        @ServiceRequestID, @ClientID, @TechnicianID, NOW(), 
                        @Location, @InstallationType, 'Pending', @Remarks, NOW()
                    )"

                Using cmd As New MySqlCommand(insertQuery, conn)
                    cmd.Parameters.AddWithValue("@ServiceRequestID", requestID)
                    cmd.Parameters.AddWithValue("@ClientID", clientID)
                    cmd.Parameters.AddWithValue("@TechnicianID", techID)
                    cmd.Parameters.AddWithValue("@Location", "To Be Determined - From Website Request")
                    cmd.Parameters.AddWithValue("@InstallationType", requestType.Replace("Installation - ", ""))
                    cmd.Parameters.AddWithValue("@Remarks", $"Converted from Service Request #{requestID}" & vbCrLf & vbCrLf & description)

                    cmd.ExecuteNonQuery()
                    Dim newInstallationID As Long = cmd.LastInsertedId

                    ' Update service request status
                    Dim updateQuery As String = "UPDATE ServiceRequests SET Status = 'Converted', LastUpdated = NOW() WHERE RequestID = @RequestID"
                    Using updateCmd As New MySqlCommand(updateQuery, conn)
                        updateCmd.Parameters.AddWithValue("@RequestID", requestID)
                        updateCmd.ExecuteNonQuery()
                    End Using

                    MessageBox.Show($"Service request converted successfully!" & vbCrLf & vbCrLf &
                                  $"Installation ID: {newInstallationID}" & vbCrLf & vbCrLf &
                                  "Please go to Installations module to:" & vbCrLf &
                                  "• Update location details" & vbCrLf &
                                  "• Assign/confirm technician" & vbCrLf &
                                  "• Set installation date" & vbCrLf &
                                  "• Configure other details",
                                  "Conversion Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            End Using

            LoadServiceRequests()

        Catch ex As Exception
            MessageBox.Show("Error converting to installation: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Filter by Status
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        FilterByStatus()
    End Sub

    Private Sub FilterByStatus()
        Dim selectedStatus As String = ComboBox1.SelectedItem.ToString()

        If selectedStatus = "All" Then
            LoadServiceRequests()
        Else
            ' Apply filter
            For Each row As DataGridViewRow In DataGridView1.Rows
                Dim status As String = row.Cells("adminServiceRequestStatus").Value.ToString()
                row.Visible = (status = selectedStatus)
            Next
        End If
    End Sub

    ' Helper Class for Technician
    Private Class TechnicianItem
        Public Property TechnicianID As Integer
        Public Property Name As String
        Public Property Specialty As String

        Public Overrides Function ToString() As String
            Return Name & If(Not String.IsNullOrEmpty(Specialty), " (" & Specialty & ")", "")
        End Function
    End Class

    ' Search functionality
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        If TextBox1.Text <> "Search" AndAlso Not String.IsNullOrWhiteSpace(TextBox1.Text) Then
            SearchRequests(TextBox1.Text)
        End If
    End Sub

    Private Sub SearchRequests(searchText As String)
        For Each row As DataGridViewRow In DataGridView1.Rows
            Dim clientInfo As String = row.Cells("adminServiceRequestsClientID").Value.ToString()
            Dim requestType As String = row.Cells("adminServiceRequestsRequestType").Value.ToString()
            Dim status As String = row.Cells("adminServiceRequestStatus").Value.ToString()

            row.Visible = clientInfo.ToLower().Contains(searchText.ToLower()) OrElse
                         requestType.ToLower().Contains(searchText.ToLower()) OrElse
                         status.ToLower().Contains(searchText.ToLower())
        Next
    End Sub

    Private Sub TextBox1_Enter(sender As Object, e As EventArgs) Handles TextBox1.Enter
        If TextBox1.Text = "Search" Then
            TextBox1.Text = ""
            TextBox1.ForeColor = Color.Black
        End If
    End Sub

    Private Sub TextBox1_Leave(sender As Object, e As EventArgs) Handles TextBox1.Leave
        If String.IsNullOrWhiteSpace(TextBox1.Text) Then
            TextBox1.Text = "Search"
            TextBox1.ForeColor = Color.DimGray
            LoadServiceRequests()
        End If
    End Sub

End Class