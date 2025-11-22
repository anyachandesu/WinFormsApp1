Imports MySql.Data.MySqlClient

Public Class Admin_CLIENTS_ViewDetails

    ' Public property to pass ClientID from main form
    Public Property ClientID As Integer = 0

    ' Form Load Event
    Private Sub Admin_CLIENTS_ViewDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If ClientID > 0 Then
            LoadClientData()
            LoadRecentRequests()
        Else
            MessageBox.Show("Invalid Client ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End If
    End Sub

    ' Load client data from database
    Private Sub LoadClientData()
        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                Dim query As String = "SELECT * FROM Clients WHERE ClientID = @ClientID"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@ClientID", ClientID)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' Display client information
                            lblClientID.Text = reader("ClientID").ToString()
                            lblFirstName.Text = If(IsDBNull(reader("FirstName")), "N/A", reader("FirstName").ToString())
                            lblLastName.Text = If(IsDBNull(reader("LastName")), "N/A", reader("LastName").ToString())
                            lblContactNumber.Text = If(IsDBNull(reader("ContactNumber")), "N/A", reader("ContactNumber").ToString())
                            lblEmail.Text = If(IsDBNull(reader("Email")), "N/A", reader("Email").ToString())
                            lblAddress.Text = If(IsDBNull(reader("Address")), "N/A", reader("Address").ToString())
                            lblCity.Text = If(IsDBNull(reader("City")), "N/A", reader("City").ToString())
                            lblProvince.Text = If(IsDBNull(reader("Province")), "N/A", reader("Province").ToString())
                            lblPostalCode.Text = If(IsDBNull(reader("PostalCode")), "N/A", reader("PostalCode").ToString())
                            lblClientType.Text = If(IsDBNull(reader("ClientType")), "N/A", reader("ClientType").ToString())
                            lblPreferredContactMethod.Text = If(IsDBNull(reader("PreferredContactMethod")), "N/A", reader("PreferredContactMethod").ToString())
                            lblModeOfPayment.Text = If(IsDBNull(reader("ModeOfPayment")), "N/A", reader("ModeOfPayment").ToString())
                            lblNotes.Text = If(IsDBNull(reader("Notes")), "No additional notes.", reader("Notes").ToString())

                            ' Date registered
                            If Not IsDBNull(reader("DateRegistered")) Then
                                lblDateRegistered.Text = Convert.ToDateTime(reader("DateRegistered")).ToString("MM/dd/yyyy")
                            Else
                                lblDateRegistered.Text = "N/A"
                            End If

                            ' Status with color
                            If Not IsDBNull(reader("Status")) Then
                                Dim status As String = reader("Status").ToString()
                                lblStatus.Text = status
                                If status = "Active" Then
                                    lblStatus.ForeColor = Color.Green
                                Else
                                    lblStatus.ForeColor = Color.Red
                                End If
                            Else
                                lblStatus.Text = "N/A"
                                lblStatus.ForeColor = Color.Gray
                            End If
                        Else
                            MessageBox.Show("Client not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

    ' Load recent service requests for this client
    Private Sub LoadRecentRequests()
        Try
            DataGridView1.Rows.Clear()

            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                Dim query As String = "SELECT RequestID, RequestType, RequestDate, Status FROM ServiceRequests WHERE ClientID = @ClientID ORDER BY RequestDate DESC LIMIT 10"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@ClientID", ClientID)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            DataGridView1.Rows.Add(
                                reader("RequestID").ToString(),
                                If(IsDBNull(reader("RequestType")), "N/A", reader("RequestType").ToString()),
                                If(IsDBNull(reader("RequestDate")), "N/A", Convert.ToDateTime(reader("RequestDate")).ToString("MM/dd/yyyy")),
                                If(IsDBNull(reader("Status")), "N/A", reader("Status").ToString())
                            )
                        End While
                    End Using
                End Using
            End Using

            ' If no requests found
            If DataGridView1.Rows.Count = 0 Then
                ' You can display a message or leave it empty
            End If

        Catch ex As MySqlException
            MessageBox.Show("Error loading service requests: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Edit Button Click Event
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        ' Open Edit form
        Dim editForm As New Admin_CLIENTS_Edit()
        editForm.ClientID = ClientID

        If editForm.ShowDialog() = DialogResult.OK Then
            ' Reload data if changes were saved
            LoadClientData()
            LoadRecentRequests()
        End If
    End Sub

    ' Close Button Click Event
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    ' View Requests Button Click Event
    Private Sub btnViewRequests_Click(sender As Object, e As EventArgs) Handles btnViewRequests.Click
        ' TODO: Open Service Requests form filtered by this client
        MessageBox.Show("View Requests - To be implemented", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Print Details Button Click Event
    Private Sub btnPrintDetails_Click(sender As Object, e As EventArgs) Handles btnPrintDetails.Click
        ' TODO: Implement print functionality
        MessageBox.Show("Print Details - To be implemented", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class