Imports MySql.Data.MySqlClient

Public Class Admin_CLIENTS_Edit

    ' Public property to pass ClientID from main form
    Public Property ClientID As Integer = 0

    ' Form Load Event
    Private Sub Admin_CLIENTS_Edit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If ClientID > 0 Then
            LoadClientData()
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
                            ' Populate form fields
                            txtClientID.Text = reader("ClientID").ToString()
                            txtFirstName.Text = If(IsDBNull(reader("FirstName")), "", reader("FirstName").ToString())
                            txtLastName.Text = If(IsDBNull(reader("LastName")), "", reader("LastName").ToString())
                            txtContactNumber.Text = If(IsDBNull(reader("ContactNumber")), "", reader("ContactNumber").ToString())
                            txtEmail.Text = If(IsDBNull(reader("Email")), "", reader("Email").ToString())
                            txtAddress.Text = If(IsDBNull(reader("Address")), "", reader("Address").ToString())
                            txtCity.Text = If(IsDBNull(reader("City")), "", reader("City").ToString())
                            txtProvince.Text = If(IsDBNull(reader("Province")), "", reader("Province").ToString())
                            txtPostalCode.Text = If(IsDBNull(reader("PostalCode")), "", reader("PostalCode").ToString())
                            txtNotes.Text = If(IsDBNull(reader("Notes")), "", reader("Notes").ToString())

                            ' Set combo boxes
                            If Not IsDBNull(reader("ClientType")) Then
                                Dim clientType As String = reader("ClientType").ToString()
                                Dim index As Integer = cboClientType.FindString(clientType)
                                If index >= 0 Then cboClientType.SelectedIndex = index
                            End If

                            If Not IsDBNull(reader("PreferredContactMethod")) Then
                                Dim contactMethod As String = reader("PreferredContactMethod").ToString()
                                Dim index As Integer = cboPreferredContactMethod.FindString(contactMethod)
                                If index >= 0 Then cboPreferredContactMethod.SelectedIndex = index
                            End If

                            If Not IsDBNull(reader("ModeOfPayment")) Then
                                Dim modeOfPayment As String = reader("ModeOfPayment").ToString()
                                Dim index As Integer = cboModeOfPayment.FindString(modeOfPayment)
                                If index >= 0 Then cboModeOfPayment.SelectedIndex = index
                            End If

                            If Not IsDBNull(reader("Status")) Then
                                Dim status As String = reader("Status").ToString()
                                Dim index As Integer = cboStatus.FindString(status)
                                If index >= 0 Then cboStatus.SelectedIndex = index
                            End If

                            ' Set date
                            If Not IsDBNull(reader("DateRegistered")) Then
                                dtpDateRegistered.Value = Convert.ToDateTime(reader("DateRegistered"))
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

    ' Update Button Click Event
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        ' Validate required fields
        If Not ValidateForm() Then
            Return
        End If

        ' Confirm update
        If MessageBox.Show("Update this client record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Prepare UPDATE query
                Dim query As String = "UPDATE Clients SET FirstName = @FirstName, LastName = @LastName, ContactNumber = @ContactNumber, Email = @Email, Address = @Address, City = @City, Province = @Province, PostalCode = @PostalCode, ClientType = @ClientType, PreferredContactMethod = @PreferredContactMethod, ModeOfPayment = @ModeOfPayment, Status = @Status, Notes = @Notes WHERE ClientID = @ClientID"

                Using cmd As New MySqlCommand(query, conn)
                    ' Add parameters
                    cmd.Parameters.AddWithValue("@ClientID", ClientID)
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim())
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim())
                    cmd.Parameters.AddWithValue("@ContactNumber", If(String.IsNullOrWhiteSpace(txtContactNumber.Text), DBNull.Value, txtContactNumber.Text.Trim()))
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim())
                    cmd.Parameters.AddWithValue("@Address", If(String.IsNullOrWhiteSpace(txtAddress.Text), DBNull.Value, txtAddress.Text.Trim()))
                    cmd.Parameters.AddWithValue("@City", If(String.IsNullOrWhiteSpace(txtCity.Text), DBNull.Value, txtCity.Text.Trim()))
                    cmd.Parameters.AddWithValue("@Province", If(String.IsNullOrWhiteSpace(txtProvince.Text), DBNull.Value, txtProvince.Text.Trim()))
                    cmd.Parameters.AddWithValue("@PostalCode", If(String.IsNullOrWhiteSpace(txtPostalCode.Text), DBNull.Value, txtPostalCode.Text.Trim()))
                    cmd.Parameters.AddWithValue("@ClientType", If(cboClientType.SelectedItem IsNot Nothing, cboClientType.SelectedItem.ToString(), DBNull.Value))
                    cmd.Parameters.AddWithValue("@PreferredContactMethod", If(cboPreferredContactMethod.SelectedItem IsNot Nothing, cboPreferredContactMethod.SelectedItem.ToString(), DBNull.Value))
                    cmd.Parameters.AddWithValue("@ModeOfPayment", If(cboModeOfPayment.SelectedItem IsNot Nothing, cboModeOfPayment.SelectedItem.ToString(), DBNull.Value))
                    cmd.Parameters.AddWithValue("@Status", If(cboStatus.SelectedItem IsNot Nothing, cboStatus.SelectedItem.ToString(), "Active"))
                    cmd.Parameters.AddWithValue("@Notes", If(String.IsNullOrWhiteSpace(txtNotes.Text), DBNull.Value, txtNotes.Text.Trim()))

                    ' Execute
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MessageBox.Show("Client updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
        ' Check required fields
        If String.IsNullOrWhiteSpace(txtFirstName.Text) Then
            MessageBox.Show("First Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtFirstName.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtLastName.Text) Then
            MessageBox.Show("Last Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLastName.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtEmail.Text) Then
            MessageBox.Show("Email is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEmail.Focus()
            Return False
        End If

        ' Validate email format
        If Not IsValidEmail(txtEmail.Text) Then
            MessageBox.Show("Invalid email format.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEmail.Focus()
            Return False
        End If

        Return True
    End Function

    ' Email validation
    Private Function IsValidEmail(email As String) As Boolean
        Try
            Dim addr = New System.Net.Mail.MailAddress(email)
            Return addr.Address = email
        Catch
            Return False
        End Try
    End Function

End Class