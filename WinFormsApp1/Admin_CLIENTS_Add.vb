Imports MySql.Data.MySqlClient
Imports System.Text

Public Class Admin_CLIENTS_Add

    ' Form Load Event
    Private Sub Admin_CLIENTS_Add_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set default values
        txtClientID.Text = "Auto-Generated"
        dtpDateRegistered.Value = DateTime.Now

        ' Set default combo box selections
        If cboStatus.Items.Count > 0 Then cboStatus.SelectedIndex = 0 ' Active
        If cboClientType.Items.Count > 0 Then cboClientType.SelectedIndex = 0
        If cboPreferredContactMethod.Items.Count > 0 Then cboPreferredContactMethod.SelectedIndex = 0
        If cboModeOfPayment.Items.Count > 0 Then cboModeOfPayment.SelectedIndex = 0

        ' Focus on first input field
        txtFirstName.Focus()
    End Sub

    ' Show/Hide Password Checkbox
    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        If chkShowPassword.Checked Then
            txtPassword.UseSystemPasswordChar = False
            txtConfirmPassword.UseSystemPasswordChar = False
        Else
            txtPassword.UseSystemPasswordChar = True
            txtConfirmPassword.UseSystemPasswordChar = True
        End If
    End Sub

    ' Save Button Click Event
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Validate required fields
        If Not ValidateForm() Then
            Return
        End If

        ' Confirm save
        If MessageBox.Show("Save this client record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Hash the password using Base64 (compatible with PHP base64_encode)
                Dim hashedPassword As String = EncodePasswordBase64(txtPassword.Text)

                ' Prepare INSERT query
                Dim query As String = "INSERT INTO Clients (FirstName, LastName, ContactNumber, Email, Password, Address, City, Province, PostalCode, ClientType, DateRegistered, PreferredContactMethod, ModeOfPayment, Status, Notes) VALUES (@FirstName, @LastName, @ContactNumber, @Email, @Password, @Address, @City, @Province, @PostalCode, @ClientType, @DateRegistered, @PreferredContactMethod, @ModeOfPayment, @Status, @Notes)"

                Using cmd As New MySqlCommand(query, conn)
                    ' Add parameters
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim())
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim())
                    cmd.Parameters.AddWithValue("@ContactNumber", If(String.IsNullOrWhiteSpace(txtContactNumber.Text), DBNull.Value, txtContactNumber.Text.Trim()))
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim())
                    cmd.Parameters.AddWithValue("@Password", hashedPassword)
                    cmd.Parameters.AddWithValue("@Address", If(String.IsNullOrWhiteSpace(txtAddress.Text), DBNull.Value, txtAddress.Text.Trim()))
                    cmd.Parameters.AddWithValue("@City", If(String.IsNullOrWhiteSpace(txtCity.Text), DBNull.Value, txtCity.Text.Trim()))
                    cmd.Parameters.AddWithValue("@Province", If(String.IsNullOrWhiteSpace(txtProvince.Text), DBNull.Value, txtProvince.Text.Trim()))
                    cmd.Parameters.AddWithValue("@PostalCode", If(String.IsNullOrWhiteSpace(txtPostalCode.Text), DBNull.Value, txtPostalCode.Text.Trim()))
                    cmd.Parameters.AddWithValue("@ClientType", If(cboClientType.SelectedItem IsNot Nothing, cboClientType.SelectedItem.ToString(), "Residential"))
                    cmd.Parameters.AddWithValue("@DateRegistered", dtpDateRegistered.Value)
                    cmd.Parameters.AddWithValue("@PreferredContactMethod", If(cboPreferredContactMethod.SelectedItem IsNot Nothing, cboPreferredContactMethod.SelectedItem.ToString(), "Email"))
                    cmd.Parameters.AddWithValue("@ModeOfPayment", If(cboModeOfPayment.SelectedItem IsNot Nothing, cboModeOfPayment.SelectedItem.ToString(), "Cash"))
                    cmd.Parameters.AddWithValue("@Status", If(cboStatus.SelectedItem IsNot Nothing, cboStatus.SelectedItem.ToString(), "Active"))
                    cmd.Parameters.AddWithValue("@Notes", If(String.IsNullOrWhiteSpace(txtNotes.Text), DBNull.Value, txtNotes.Text.Trim()))

                    ' Execute
                    cmd.ExecuteNonQuery()

                    ' Success message with login credentials
                    MessageBox.Show("Client added successfully!" & vbCrLf & vbCrLf &
                                  "Login Credentials:" & vbCrLf &
                                  "Email: " & txtEmail.Text & vbCrLf &
                                  "Password: " & txtPassword.Text & vbCrLf & vbCrLf &
                                  "Client can now log in to the website.",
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

        ' Validate password
        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Password is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return False
        End If

        If txtPassword.Text.Length < 6 Then
            MessageBox.Show("Password must be at least 6 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return False
        End If

        ' Validate password confirmation
        If txtPassword.Text <> txtConfirmPassword.Text Then
            MessageBox.Show("Passwords do not match!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtConfirmPassword.Focus()
            Return False
        End If

        ' Check if email already exists
        If EmailExists(txtEmail.Text) Then
            MessageBox.Show("This email is already registered.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEmail.Focus()
            Return False
        End If

        Return True
    End Function

    ' Check if email already exists
    Private Function EmailExists(email As String) As Boolean
        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                Dim query As String = "SELECT COUNT(*) FROM Clients WHERE Email = @Email"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Email", email.Trim())

                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Return count > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error checking email: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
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

    ' Encode password using Base64 (compatible with PHP)
    Private Function EncodePasswordBase64(password As String) As String
        Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
        Return Convert.ToBase64String(bytes)
    End Function

    ' Clear all form fields
    Private Sub ClearForm()
        txtFirstName.Clear()
        txtLastName.Clear()
        txtContactNumber.Clear()
        txtEmail.Clear()
        txtPassword.Clear()
        txtConfirmPassword.Clear()
        txtAddress.Clear()
        txtCity.Clear()
        txtProvince.Clear()
        txtPostalCode.Clear()
        txtNotes.Clear()

        If cboClientType.Items.Count > 0 Then cboClientType.SelectedIndex = 0
        If cboPreferredContactMethod.Items.Count > 0 Then cboPreferredContactMethod.SelectedIndex = 0
        If cboModeOfPayment.Items.Count > 0 Then cboModeOfPayment.SelectedIndex = 0
        If cboStatus.Items.Count > 0 Then cboStatus.SelectedIndex = 0

        chkShowPassword.Checked = False
        dtpDateRegistered.Value = DateTime.Now
        txtFirstName.Focus()
    End Sub

End Class