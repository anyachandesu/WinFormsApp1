<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Admin_CLIENTS_Add
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Admin_CLIENTS_Add))
        Panel1 = New Panel()
        PictureBox1 = New PictureBox()
        lblTitle = New Label()
        Label1 = New Label()
        txtClientID = New TextBox()
        Label2 = New Label()
        txtFirstName = New TextBox()
        Label3 = New Label()
        txtLastName = New TextBox()
        Label4 = New Label()
        txtContactNumber = New TextBox()
        Label5 = New Label()
        txtEmail = New TextBox()
        Label16 = New Label()
        txtPassword = New TextBox()
        Label17 = New Label()
        txtConfirmPassword = New TextBox()
        chkShowPassword = New CheckBox()
        Label6 = New Label()
        txtAddress = New TextBox()
        Label7 = New Label()
        txtCity = New TextBox()
        Label8 = New Label()
        txtProvince = New TextBox()
        Label9 = New Label()
        txtPostalCode = New TextBox()
        Label10 = New Label()
        cboClientType = New ComboBox()
        Label11 = New Label()
        dtpDateRegistered = New DateTimePicker()
        Label12 = New Label()
        cboPreferredContactMethod = New ComboBox()
        Label13 = New Label()
        cboModeOfPayment = New ComboBox()
        Label14 = New Label()
        cboStatus = New ComboBox()
        Label15 = New Label()
        txtNotes = New TextBox()
        btnSave = New Button()
        btnCancel = New Button()
        btnClear = New Button()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.MidnightBlue
        Panel1.Controls.Add(PictureBox1)
        Panel1.Controls.Add(lblTitle)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1100, 100)
        Panel1.TabIndex = 0
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(20, 10)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(80, 80)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Verdana", 36.0F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(120, 20)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(400, 59)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Add New Client"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Verdana", 14.0F)
        Label1.Location = New Point(50, 130)
        Label1.Name = "Label1"
        Label1.Size = New Size(103, 23)
        Label1.TabIndex = 1
        Label1.Text = "Client ID:"
        ' 
        ' txtClientID
        ' 
        txtClientID.Enabled = False
        txtClientID.Font = New Font("Verdana", 14.0F)
        txtClientID.Location = New Point(280, 127)
        txtClientID.Name = "txtClientID"
        txtClientID.Size = New Size(300, 30)
        txtClientID.TabIndex = 2
        txtClientID.Text = "Auto-Generated"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Verdana", 14.0F)
        Label2.Location = New Point(50, 180)
        Label2.Name = "Label2"
        Label2.Size = New Size(127, 23)
        Label2.TabIndex = 3
        Label2.Text = "First Name:"
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Font = New Font("Verdana", 14.0F)
        txtFirstName.Location = New Point(280, 177)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(300, 30)
        txtFirstName.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Verdana", 14.0F)
        Label3.Location = New Point(50, 230)
        Label3.Name = "Label3"
        Label3.Size = New Size(123, 23)
        Label3.TabIndex = 5
        Label3.Text = "Last Name:"
        ' 
        ' txtLastName
        ' 
        txtLastName.Font = New Font("Verdana", 14.0F)
        txtLastName.Location = New Point(280, 227)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(300, 30)
        txtLastName.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Verdana", 14.0F)
        Label4.Location = New Point(50, 280)
        Label4.Name = "Label4"
        Label4.Size = New Size(183, 23)
        Label4.TabIndex = 7
        Label4.Text = "Contact Number:"
        ' 
        ' txtContactNumber
        ' 
        txtContactNumber.Font = New Font("Verdana", 14.0F)
        txtContactNumber.Location = New Point(280, 277)
        txtContactNumber.Name = "txtContactNumber"
        txtContactNumber.Size = New Size(300, 30)
        txtContactNumber.TabIndex = 8
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Verdana", 14.0F)
        Label5.Location = New Point(50, 330)
        Label5.Name = "Label5"
        Label5.Size = New Size(74, 23)
        Label5.TabIndex = 9
        Label5.Text = "Email:"
        ' 
        ' txtEmail
        ' 
        txtEmail.Font = New Font("Verdana", 14.0F)
        txtEmail.Location = New Point(280, 327)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(300, 30)
        txtEmail.TabIndex = 10
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Verdana", 14.0F)
        Label16.Location = New Point(50, 380)
        Label16.Name = "Label16"
        Label16.Size = New Size(111, 23)
        Label16.TabIndex = 34
        Label16.Text = "Password:"
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Verdana", 14.0F)
        txtPassword.Location = New Point(280, 377)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(300, 30)
        txtPassword.TabIndex = 35
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Verdana", 14.0F)
        Label17.Location = New Point(50, 430)
        Label17.Name = "Label17"
        Label17.Size = New Size(197, 23)
        Label17.TabIndex = 36
        Label17.Text = "Confirm Password:"
        ' 
        ' txtConfirmPassword
        ' 
        txtConfirmPassword.Font = New Font("Verdana", 14.0F)
        txtConfirmPassword.Location = New Point(280, 427)
        txtConfirmPassword.Name = "txtConfirmPassword"
        txtConfirmPassword.Size = New Size(300, 30)
        txtConfirmPassword.TabIndex = 37
        txtConfirmPassword.UseSystemPasswordChar = True
        ' 
        ' chkShowPassword
        ' 
        chkShowPassword.AutoSize = True
        chkShowPassword.Font = New Font("Verdana", 10.0F)
        chkShowPassword.Location = New Point(280, 465)
        chkShowPassword.Name = "chkShowPassword"
        chkShowPassword.Size = New Size(142, 21)
        chkShowPassword.TabIndex = 38
        chkShowPassword.Text = "Show Password"
        chkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Verdana", 14.0F)
        Label6.Location = New Point(50, 510)
        Label6.Name = "Label6"
        Label6.Size = New Size(98, 23)
        Label6.TabIndex = 11
        Label6.Text = "Address:"
        ' 
        ' txtAddress
        ' 
        txtAddress.Font = New Font("Verdana", 14.0F)
        txtAddress.Location = New Point(280, 507)
        txtAddress.Multiline = True
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(300, 60)
        txtAddress.TabIndex = 12
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Verdana", 14.0F)
        Label7.Location = New Point(50, 590)
        Label7.Name = "Label7"
        Label7.Size = New Size(57, 23)
        Label7.TabIndex = 13
        Label7.Text = "City:"
        ' 
        ' txtCity
        ' 
        txtCity.Font = New Font("Verdana", 14.0F)
        txtCity.Location = New Point(280, 587)
        txtCity.Name = "txtCity"
        txtCity.Size = New Size(300, 30)
        txtCity.TabIndex = 14
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Verdana", 14.0F)
        Label8.Location = New Point(620, 180)
        Label8.Name = "Label8"
        Label8.Size = New Size(104, 23)
        Label8.TabIndex = 15
        Label8.Text = "Province:"
        ' 
        ' txtProvince
        ' 
        txtProvince.Font = New Font("Verdana", 14.0F)
        txtProvince.Location = New Point(750, 177)
        txtProvince.Name = "txtProvince"
        txtProvince.Size = New Size(300, 30)
        txtProvince.TabIndex = 16
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Verdana", 14.0F)
        Label9.Location = New Point(620, 230)
        Label9.Name = "Label9"
        Label9.Size = New Size(136, 23)
        Label9.TabIndex = 17
        Label9.Text = "Postal Code:"
        ' 
        ' txtPostalCode
        ' 
        txtPostalCode.Font = New Font("Verdana", 14.0F)
        txtPostalCode.Location = New Point(750, 227)
        txtPostalCode.Name = "txtPostalCode"
        txtPostalCode.Size = New Size(300, 30)
        txtPostalCode.TabIndex = 18
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Verdana", 14.0F)
        Label10.Location = New Point(620, 280)
        Label10.Name = "Label10"
        Label10.Size = New Size(130, 23)
        Label10.TabIndex = 19
        Label10.Text = "Client Type:"
        ' 
        ' cboClientType
        ' 
        cboClientType.Font = New Font("Verdana", 14.0F)
        cboClientType.FormattingEnabled = True
        cboClientType.Items.AddRange(New Object() {"Residential", "Corporate", "Government"})
        cboClientType.Location = New Point(750, 277)
        cboClientType.Name = "cboClientType"
        cboClientType.Size = New Size(300, 31)
        cboClientType.TabIndex = 20
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Verdana", 14.0F)
        Label11.Location = New Point(620, 330)
        Label11.Name = "Label11"
        Label11.Size = New Size(176, 23)
        Label11.TabIndex = 21
        Label11.Text = "Date Registered:"
        ' 
        ' dtpDateRegistered
        ' 
        dtpDateRegistered.Font = New Font("Verdana", 14.0F)
        dtpDateRegistered.Format = DateTimePickerFormat.Short
        dtpDateRegistered.Location = New Point(750, 327)
        dtpDateRegistered.Name = "dtpDateRegistered"
        dtpDateRegistered.Size = New Size(300, 30)
        dtpDateRegistered.TabIndex = 22
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Verdana", 14.0F)
        Label12.Location = New Point(620, 380)
        Label12.Name = "Label12"
        Label12.Size = New Size(241, 23)
        Label12.TabIndex = 23
        Label12.Text = "Preferred Contact Method:"
        ' 
        ' cboPreferredContactMethod
        ' 
        cboPreferredContactMethod.Font = New Font("Verdana", 14.0F)
        cboPreferredContactMethod.FormattingEnabled = True
        cboPreferredContactMethod.Items.AddRange(New Object() {"Phone", "Email", "SMS", "Both"})
        cboPreferredContactMethod.Location = New Point(620, 410)
        cboPreferredContactMethod.Name = "cboPreferredContactMethod"
        cboPreferredContactMethod.Size = New Size(430, 31)
        cboPreferredContactMethod.TabIndex = 24
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Verdana", 14.0F)
        Label13.Location = New Point(620, 460)
        Label13.Name = "Label13"
        Label13.Size = New Size(191, 23)
        Label13.TabIndex = 25
        Label13.Text = "Mode of Payment:"
        ' 
        ' cboModeOfPayment
        ' 
        cboModeOfPayment.Font = New Font("Verdana", 14.0F)
        cboModeOfPayment.FormattingEnabled = True
        cboModeOfPayment.Items.AddRange(New Object() {"Cash", "Credit Card", "Debit Card", "GCash", "Bank Transfer", "Check"})
        cboModeOfPayment.Location = New Point(620, 490)
        cboModeOfPayment.Name = "cboModeOfPayment"
        cboModeOfPayment.Size = New Size(430, 31)
        cboModeOfPayment.TabIndex = 26
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Verdana", 14.0F)
        Label14.Location = New Point(50, 640)
        Label14.Name = "Label14"
        Label14.Size = New Size(81, 23)
        Label14.TabIndex = 27
        Label14.Text = "Status:"
        ' 
        ' cboStatus
        ' 
        cboStatus.Font = New Font("Verdana", 14.0F)
        cboStatus.FormattingEnabled = True
        cboStatus.Items.AddRange(New Object() {"Active", "Inactive"})
        cboStatus.Location = New Point(280, 637)
        cboStatus.Name = "cboStatus"
        cboStatus.Size = New Size(300, 31)
        cboStatus.TabIndex = 28
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Verdana", 14.0F)
        Label15.Location = New Point(50, 690)
        Label15.Name = "Label15"
        Label15.Size = New Size(77, 23)
        Label15.TabIndex = 29
        Label15.Text = "Notes:"
        ' 
        ' txtNotes
        ' 
        txtNotes.Font = New Font("Verdana", 14.0F)
        txtNotes.Location = New Point(280, 687)
        txtNotes.Multiline = True
        txtNotes.Name = "txtNotes"
        txtNotes.Size = New Size(770, 80)
        txtNotes.TabIndex = 30
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.MidnightBlue
        btnSave.Font = New Font("Verdana", 18.0F, FontStyle.Bold)
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(620, 800)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(150, 60)
        btnSave.TabIndex = 31
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.DarkGray
        btnCancel.Font = New Font("Verdana", 18.0F, FontStyle.Bold)
        btnCancel.ForeColor = Color.White
        btnCancel.Location = New Point(900, 800)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(150, 60)
        btnCancel.TabIndex = 32
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.Orange
        btnClear.Font = New Font("Verdana", 18.0F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(780, 800)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(110, 60)
        btnClear.TabIndex = 33
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' Admin_CLIENTS_Add
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1100, 890)
        Controls.Add(btnClear)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        Controls.Add(txtNotes)
        Controls.Add(Label15)
        Controls.Add(cboStatus)
        Controls.Add(Label14)
        Controls.Add(cboModeOfPayment)
        Controls.Add(Label13)
        Controls.Add(cboPreferredContactMethod)
        Controls.Add(Label12)
        Controls.Add(dtpDateRegistered)
        Controls.Add(Label11)
        Controls.Add(cboClientType)
        Controls.Add(Label10)
        Controls.Add(txtPostalCode)
        Controls.Add(Label9)
        Controls.Add(txtProvince)
        Controls.Add(Label8)
        Controls.Add(txtCity)
        Controls.Add(Label7)
        Controls.Add(txtAddress)
        Controls.Add(Label6)
        Controls.Add(chkShowPassword)
        Controls.Add(txtConfirmPassword)
        Controls.Add(Label17)
        Controls.Add(txtPassword)
        Controls.Add(Label16)
        Controls.Add(txtEmail)
        Controls.Add(Label5)
        Controls.Add(txtContactNumber)
        Controls.Add(Label4)
        Controls.Add(txtLastName)
        Controls.Add(Label3)
        Controls.Add(txtFirstName)
        Controls.Add(Label2)
        Controls.Add(txtClientID)
        Controls.Add(Label1)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "Admin_CLIENTS_Add"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Add New Client"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtClientID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtContactNumber As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtConfirmPassword As TextBox
    Friend WithEvents chkShowPassword As CheckBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtCity As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtProvince As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtPostalCode As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents cboClientType As ComboBox
    Friend WithEvents Label11 As Label
    Friend WithEvents dtpDateRegistered As DateTimePicker
    Friend WithEvents Label12 As Label
    Friend WithEvents cboPreferredContactMethod As ComboBox
    Friend WithEvents Label13 As Label
    Friend WithEvents cboModeOfPayment As ComboBox
    Friend WithEvents Label14 As Label
    Friend WithEvents cboStatus As ComboBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtNotes As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnClear As Button
End Class