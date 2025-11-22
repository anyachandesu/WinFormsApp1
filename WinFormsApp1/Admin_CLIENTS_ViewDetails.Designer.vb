<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Admin_CLIENTS_ViewDetails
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
        Panel1 = New Panel()
        PictureBox1 = New PictureBox()
        lblTitle = New Label()
        GroupBox1 = New GroupBox()
        lblEmail = New Label()
        Label5 = New Label()
        lblContactNumber = New Label()
        Label4 = New Label()
        lblLastName = New Label()
        Label3 = New Label()
        lblFirstName = New Label()
        Label2 = New Label()
        lblClientID = New Label()
        Label1 = New Label()
        GroupBox2 = New GroupBox()
        lblPostalCode = New Label()
        Label9 = New Label()
        lblProvince = New Label()
        Label8 = New Label()
        lblCity = New Label()
        Label7 = New Label()
        lblAddress = New Label()
        Label6 = New Label()
        GroupBox3 = New GroupBox()
        lblStatus = New Label()
        Label14 = New Label()
        lblModeOfPayment = New Label()
        Label13 = New Label()
        lblPreferredContactMethod = New Label()
        Label12 = New Label()
        lblDateRegistered = New Label()
        Label11 = New Label()
        lblClientType = New Label()
        Label10 = New Label()
        GroupBox4 = New GroupBox()
        lblNotes = New Label()
        btnEdit = New Button()
        btnClose = New Button()
        btnViewRequests = New Button()
        btnPrintDetails = New Button()
        DataGridView1 = New DataGridView()
        RequestID = New DataGridViewTextBoxColumn()
        RequestType = New DataGridViewTextBoxColumn()
        RequestDate = New DataGridViewTextBoxColumn()
        StatusColumn = New DataGridViewTextBoxColumn()
        Label15 = New Label()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox4.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.MidnightBlue
        Panel1.Controls.Add(PictureBox1)
        Panel1.Controls.Add(lblTitle)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1300, 100)
        Panel1.TabIndex = 0
        ' 
        ' PictureBox1
        ' 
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
        lblTitle.Font = New Font("Verdana", 36F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(120, 20)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(483, 73)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Client Details"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(lblEmail)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(lblContactNumber)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(lblLastName)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(lblFirstName)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(lblClientID)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Font = New Font("Verdana", 16F, FontStyle.Bold)
        GroupBox1.Location = New Point(30, 120)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(600, 280)
        GroupBox1.TabIndex = 1
        GroupBox1.TabStop = False
        GroupBox1.Text = "Personal Information"
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Font = New Font("Verdana", 14F)
        lblEmail.ForeColor = Color.MidnightBlue
        lblEmail.Location = New Point(250, 205)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(321, 29)
        lblEmail.TabIndex = 9
        lblEmail.Text = "juan.delacruz@email.com"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Verdana", 14F)
        Label5.Location = New Point(30, 205)
        Label5.Name = "Label5"
        Label5.Size = New Size(88, 29)
        Label5.TabIndex = 8
        Label5.Text = "Email:"
        ' 
        ' lblContactNumber
        ' 
        lblContactNumber.AutoSize = True
        lblContactNumber.Font = New Font("Verdana", 14F)
        lblContactNumber.ForeColor = Color.MidnightBlue
        lblContactNumber.Location = New Point(250, 165)
        lblContactNumber.Name = "lblContactNumber"
        lblContactNumber.Size = New Size(178, 29)
        lblContactNumber.TabIndex = 7
        lblContactNumber.Text = "09123456789"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Verdana", 14F)
        Label4.Location = New Point(30, 165)
        Label4.Name = "Label4"
        Label4.Size = New Size(219, 29)
        Label4.TabIndex = 6
        Label4.Text = "Contact Number:"
        ' 
        ' lblLastName
        ' 
        lblLastName.AutoSize = True
        lblLastName.Font = New Font("Verdana", 14F)
        lblLastName.ForeColor = Color.MidnightBlue
        lblLastName.Location = New Point(250, 125)
        lblLastName.Name = "lblLastName"
        lblLastName.Size = New Size(129, 29)
        lblLastName.TabIndex = 5
        lblLastName.Text = "Dela Cruz"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Verdana", 14F)
        Label3.Location = New Point(30, 125)
        Label3.Name = "Label3"
        Label3.Size = New Size(150, 29)
        Label3.TabIndex = 4
        Label3.Text = "Last Name:"
        ' 
        ' lblFirstName
        ' 
        lblFirstName.AutoSize = True
        lblFirstName.Font = New Font("Verdana", 14F)
        lblFirstName.ForeColor = Color.MidnightBlue
        lblFirstName.Location = New Point(250, 85)
        lblFirstName.Name = "lblFirstName"
        lblFirstName.Size = New Size(68, 29)
        lblFirstName.TabIndex = 3
        lblFirstName.Text = "Juan"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Verdana", 14F)
        Label2.Location = New Point(30, 85)
        Label2.Name = "Label2"
        Label2.Size = New Size(153, 29)
        Label2.TabIndex = 2
        Label2.Text = "First Name:"
        ' 
        ' lblClientID
        ' 
        lblClientID.AutoSize = True
        lblClientID.Font = New Font("Verdana", 14F)
        lblClientID.ForeColor = Color.MidnightBlue
        lblClientID.Location = New Point(250, 45)
        lblClientID.Name = "lblClientID"
        lblClientID.Size = New Size(88, 29)
        lblClientID.TabIndex = 1
        lblClientID.Text = "00001"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Verdana", 14F)
        Label1.Location = New Point(30, 45)
        Label1.Name = "Label1"
        Label1.Size = New Size(128, 29)
        Label1.TabIndex = 0
        Label1.Text = "Client ID:"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(lblPostalCode)
        GroupBox2.Controls.Add(Label9)
        GroupBox2.Controls.Add(lblProvince)
        GroupBox2.Controls.Add(Label8)
        GroupBox2.Controls.Add(lblCity)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(lblAddress)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Font = New Font("Verdana", 16F, FontStyle.Bold)
        GroupBox2.Location = New Point(660, 120)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(600, 280)
        GroupBox2.TabIndex = 2
        GroupBox2.TabStop = False
        GroupBox2.Text = "Address Information"
        ' 
        ' lblPostalCode
        ' 
        lblPostalCode.AutoSize = True
        lblPostalCode.Font = New Font("Verdana", 14F)
        lblPostalCode.ForeColor = Color.MidnightBlue
        lblPostalCode.Location = New Point(180, 205)
        lblPostalCode.Name = "lblPostalCode"
        lblPostalCode.Size = New Size(73, 29)
        lblPostalCode.TabIndex = 7
        lblPostalCode.Text = "4600"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Verdana", 14F)
        Label9.Location = New Point(30, 205)
        Label9.Name = "Label9"
        Label9.Size = New Size(163, 29)
        Label9.TabIndex = 6
        Label9.Text = "Postal Code:"
        ' 
        ' lblProvince
        ' 
        lblProvince.AutoSize = True
        lblProvince.Font = New Font("Verdana", 14F)
        lblProvince.ForeColor = Color.MidnightBlue
        lblProvince.Location = New Point(180, 165)
        lblProvince.Name = "lblProvince"
        lblProvince.Size = New Size(213, 29)
        lblProvince.TabIndex = 5
        lblProvince.Text = "Camarines Norte"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Verdana", 14F)
        Label8.Location = New Point(30, 165)
        Label8.Name = "Label8"
        Label8.Size = New Size(125, 29)
        Label8.TabIndex = 4
        Label8.Text = "Province:"
        ' 
        ' lblCity
        ' 
        lblCity.AutoSize = True
        lblCity.Font = New Font("Verdana", 14F)
        lblCity.ForeColor = Color.MidnightBlue
        lblCity.Location = New Point(180, 125)
        lblCity.Name = "lblCity"
        lblCity.Size = New Size(69, 29)
        lblCity.TabIndex = 3
        lblCity.Text = "Daet"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Verdana", 14F)
        Label7.Location = New Point(30, 125)
        Label7.Name = "Label7"
        Label7.Size = New Size(70, 29)
        Label7.TabIndex = 2
        Label7.Text = "City:"
        ' 
        ' lblAddress
        ' 
        lblAddress.Font = New Font("Verdana", 14F)
        lblAddress.ForeColor = Color.MidnightBlue
        lblAddress.Location = New Point(180, 45)
        lblAddress.Name = "lblAddress"
        lblAddress.Size = New Size(400, 60)
        lblAddress.TabIndex = 1
        lblAddress.Text = "123 Sample Street, Barangay 1"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Verdana", 14F)
        Label6.Location = New Point(30, 45)
        Label6.Name = "Label6"
        Label6.Size = New Size(120, 29)
        Label6.TabIndex = 0
        Label6.Text = "Address:"
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(lblStatus)
        GroupBox3.Controls.Add(Label14)
        GroupBox3.Controls.Add(lblModeOfPayment)
        GroupBox3.Controls.Add(Label13)
        GroupBox3.Controls.Add(lblPreferredContactMethod)
        GroupBox3.Controls.Add(Label12)
        GroupBox3.Controls.Add(lblDateRegistered)
        GroupBox3.Controls.Add(Label11)
        GroupBox3.Controls.Add(lblClientType)
        GroupBox3.Controls.Add(Label10)
        GroupBox3.Font = New Font("Verdana", 16F, FontStyle.Bold)
        GroupBox3.Location = New Point(30, 420)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(600, 280)
        GroupBox3.TabIndex = 3
        GroupBox3.TabStop = False
        GroupBox3.Text = "Account Information"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Verdana", 14F, FontStyle.Bold)
        lblStatus.ForeColor = Color.Green
        lblStatus.Location = New Point(280, 205)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(97, 29)
        lblStatus.TabIndex = 9
        lblStatus.Text = "Active"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Verdana", 14F)
        Label14.Location = New Point(30, 205)
        Label14.Name = "Label14"
        Label14.Size = New Size(100, 29)
        Label14.TabIndex = 8
        Label14.Text = "Status:"
        ' 
        ' lblModeOfPayment
        ' 
        lblModeOfPayment.AutoSize = True
        lblModeOfPayment.Font = New Font("Verdana", 14F)
        lblModeOfPayment.ForeColor = Color.MidnightBlue
        lblModeOfPayment.Location = New Point(280, 165)
        lblModeOfPayment.Name = "lblModeOfPayment"
        lblModeOfPayment.Size = New Size(72, 29)
        lblModeOfPayment.TabIndex = 7
        lblModeOfPayment.Text = "Cash"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Verdana", 14F)
        Label13.Location = New Point(30, 165)
        Label13.Name = "Label13"
        Label13.Size = New Size(229, 29)
        Label13.TabIndex = 6
        Label13.Text = "Mode of Payment:"
        ' 
        ' lblPreferredContactMethod
        ' 
        lblPreferredContactMethod.AutoSize = True
        lblPreferredContactMethod.Font = New Font("Verdana", 14F)
        lblPreferredContactMethod.ForeColor = Color.MidnightBlue
        lblPreferredContactMethod.Location = New Point(280, 125)
        lblPreferredContactMethod.Name = "lblPreferredContactMethod"
        lblPreferredContactMethod.Size = New Size(77, 29)
        lblPreferredContactMethod.TabIndex = 5
        lblPreferredContactMethod.Text = "Email"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Verdana", 14F)
        Label12.Location = New Point(30, 125)
        Label12.Name = "Label12"
        Label12.Size = New Size(233, 29)
        Label12.TabIndex = 4
        Label12.Text = "Preferred Contact:"
        ' 
        ' lblDateRegistered
        ' 
        lblDateRegistered.AutoSize = True
        lblDateRegistered.Font = New Font("Verdana", 14F)
        lblDateRegistered.ForeColor = Color.MidnightBlue
        lblDateRegistered.Location = New Point(280, 85)
        lblDateRegistered.Name = "lblDateRegistered"
        lblDateRegistered.Size = New Size(155, 29)
        lblDateRegistered.TabIndex = 3
        lblDateRegistered.Text = "11/22/2025"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Verdana", 14F)
        Label11.Location = New Point(30, 85)
        Label11.Name = "Label11"
        Label11.Size = New Size(214, 29)
        Label11.TabIndex = 2
        Label11.Text = "Date Registered:"
        ' 
        ' lblClientType
        ' 
        lblClientType.AutoSize = True
        lblClientType.Font = New Font("Verdana", 14F)
        lblClientType.ForeColor = Color.MidnightBlue
        lblClientType.Location = New Point(280, 45)
        lblClientType.Name = "lblClientType"
        lblClientType.Size = New Size(141, 29)
        lblClientType.TabIndex = 1
        lblClientType.Text = "Residential"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Verdana", 14F)
        Label10.Location = New Point(30, 45)
        Label10.Name = "Label10"
        Label10.Size = New Size(155, 29)
        Label10.TabIndex = 0
        Label10.Text = "Client Type:"
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(lblNotes)
        GroupBox4.Font = New Font("Verdana", 16F, FontStyle.Bold)
        GroupBox4.Location = New Point(660, 420)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Size = New Size(600, 150)
        GroupBox4.TabIndex = 4
        GroupBox4.TabStop = False
        GroupBox4.Text = "Additional Notes"
        ' 
        ' lblNotes
        ' 
        lblNotes.Font = New Font("Verdana", 12F)
        lblNotes.ForeColor = Color.DimGray
        lblNotes.Location = New Point(30, 40)
        lblNotes.Name = "lblNotes"
        lblNotes.Size = New Size(550, 90)
        lblNotes.TabIndex = 0
        lblNotes.Text = "No additional notes."
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.MidnightBlue
        btnEdit.Font = New Font("Verdana", 16F, FontStyle.Bold)
        btnEdit.ForeColor = Color.White
        btnEdit.Location = New Point(660, 590)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(140, 55)
        btnEdit.TabIndex = 5
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnClose
        ' 
        btnClose.BackColor = Color.DarkGray
        btnClose.Font = New Font("Verdana", 16F, FontStyle.Bold)
        btnClose.ForeColor = Color.White
        btnClose.Location = New Point(1120, 590)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(140, 55)
        btnClose.TabIndex = 6
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' btnViewRequests
        ' 
        btnViewRequests.BackColor = Color.DarkOrange
        btnViewRequests.Font = New Font("Verdana", 16F, FontStyle.Bold)
        btnViewRequests.ForeColor = Color.White
        btnViewRequests.Location = New Point(815, 590)
        btnViewRequests.Name = "btnViewRequests"
        btnViewRequests.Size = New Size(140, 55)
        btnViewRequests.TabIndex = 7
        btnViewRequests.Text = "Requests"
        btnViewRequests.UseVisualStyleBackColor = False
        ' 
        ' btnPrintDetails
        ' 
        btnPrintDetails.BackColor = Color.SeaGreen
        btnPrintDetails.Font = New Font("Verdana", 16F, FontStyle.Bold)
        btnPrintDetails.ForeColor = Color.White
        btnPrintDetails.Location = New Point(970, 590)
        btnPrintDetails.Name = "btnPrintDetails"
        btnPrintDetails.Size = New Size(140, 55)
        btnPrintDetails.TabIndex = 8
        btnPrintDetails.Text = "Print"
        btnPrintDetails.UseVisualStyleBackColor = False
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {RequestID, RequestType, RequestDate, StatusColumn})
        DataGridView1.Location = New Point(30, 745)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(1230, 200)
        DataGridView1.TabIndex = 9
        ' 
        ' RequestID
        ' 
        RequestID.HeaderText = "Request ID"
        RequestID.MinimumWidth = 6
        RequestID.Name = "RequestID"
        RequestID.ReadOnly = True
        ' 
        ' RequestType
        ' 
        RequestType.HeaderText = "Request Type"
        RequestType.MinimumWidth = 6
        RequestType.Name = "RequestType"
        RequestType.ReadOnly = True
        ' 
        ' RequestDate
        ' 
        RequestDate.HeaderText = "Request Date"
        RequestDate.MinimumWidth = 6
        RequestDate.Name = "RequestDate"
        RequestDate.ReadOnly = True
        ' 
        ' StatusColumn
        ' 
        StatusColumn.HeaderText = "Status"
        StatusColumn.MinimumWidth = 6
        StatusColumn.Name = "StatusColumn"
        StatusColumn.ReadOnly = True
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Verdana", 16F, FontStyle.Bold)
        Label15.Location = New Point(30, 710)
        Label15.Name = "Label15"
        Label15.Size = New Size(386, 32)
        Label15.TabIndex = 10
        Label15.Text = "Recent Service Requests"
        ' 
        ' Admin_CLIENTS_ViewDetails
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1290, 970)
        Controls.Add(Label15)
        Controls.Add(DataGridView1)
        Controls.Add(btnPrintDetails)
        Controls.Add(btnViewRequests)
        Controls.Add(btnClose)
        Controls.Add(btnEdit)
        Controls.Add(GroupBox4)
        Controls.Add(GroupBox3)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "Admin_CLIENTS_ViewDetails"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Client Details"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox4.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblClientID As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblFirstName As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblLastName As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblContactNumber As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lblAddress As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblCity As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lblProvince As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblPostalCode As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents lblClientType As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents lblDateRegistered As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents lblPreferredContactMethod As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents lblModeOfPayment As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents lblNotes As Label
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnViewRequests As Button
    Friend WithEvents btnPrintDetails As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents RequestID As DataGridViewTextBoxColumn
    Friend WithEvents RequestType As DataGridViewTextBoxColumn
    Friend WithEvents RequestDate As DataGridViewTextBoxColumn
    Friend WithEvents StatusColumn As DataGridViewTextBoxColumn

    Friend WithEvents Label15 As Label
End Class