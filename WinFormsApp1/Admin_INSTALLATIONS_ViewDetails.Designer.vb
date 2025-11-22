<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Admin_INSTALLATIONS_ViewDetails
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        GroupBox1 = New GroupBox()
        lblStatus = New Label()
        Label19 = New Label()
        lblInstallationType = New Label()
        Label17 = New Label()
        lblLocation = New Label()
        Label15 = New Label()
        lblInstallationDate = New Label()
        Label13 = New Label()
        lblInstallationID = New Label()
        Label2 = New Label()
        GroupBox2 = New GroupBox()
        lblClientCity = New Label()
        Label24 = New Label()
        lblClientEmail = New Label()
        Label22 = New Label()
        lblClientPhone = New Label()
        Label20 = New Label()
        lblClientName = New Label()
        Label4 = New Label()
        GroupBox3 = New GroupBox()
        lblTechnicianSpecialty = New Label()
        Label28 = New Label()
        lblTechnicianPhone = New Label()
        Label26 = New Label()
        lblTechnicianName = New Label()
        Label6 = New Label()
        GroupBox4 = New GroupBox()
        lblRemarks = New Label()
        Label35 = New Label()
        lblAssignedTeam = New Label()
        Label33 = New Label()
        lblWarrantyPeriod = New Label()
        Label31 = New Label()
        lblTotalCost = New Label()
        Label29 = New Label()
        lblEndTime = New Label()
        Label12 = New Label()
        lblStartTime = New Label()
        Label10 = New Label()
        lblNumberOfDevices = New Label()
        Label8 = New Label()
        GroupBox5 = New GroupBox()
        DataGridView1 = New DataGridView()
        DeviceID = New DataGridViewTextBoxColumn()
        DeviceType = New DataGridViewTextBoxColumn()
        DeviceBrand = New DataGridViewTextBoxColumn()
        DeviceModel = New DataGridViewTextBoxColumn()
        DeviceSerialNumber = New DataGridViewTextBoxColumn()
        GroupBox6 = New GroupBox()
        DataGridView2 = New DataGridView()
        MaintenanceID = New DataGridViewTextBoxColumn()
        MaintenanceDate = New DataGridViewTextBoxColumn()
        MaintenanceType = New DataGridViewTextBoxColumn()
        MaintenanceStatus = New DataGridViewTextBoxColumn()
        btnEdit = New Button()
        btnClose = New Button()
        btnPrint = New Button()
        btnViewMaintenance = New Button()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox4.SuspendLayout()
        GroupBox5.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox6.SuspendLayout()
        CType(DataGridView2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Verdana", 28.2F, FontStyle.Bold)
        Label1.Location = New Point(30, 38)
        Label1.Name = "Label1"
        Label1.Size = New Size(527, 57)
        Label1.TabIndex = 0
        Label1.Text = "Installation Details"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(lblStatus)
        GroupBox1.Controls.Add(Label19)
        GroupBox1.Controls.Add(lblInstallationType)
        GroupBox1.Controls.Add(Label17)
        GroupBox1.Controls.Add(lblLocation)
        GroupBox1.Controls.Add(Label15)
        GroupBox1.Controls.Add(lblInstallationDate)
        GroupBox1.Controls.Add(Label13)
        GroupBox1.Controls.Add(lblInstallationID)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Font = New Font("Verdana", 12.0F, FontStyle.Bold)
        GroupBox1.Location = New Point(40, 138)
        GroupBox1.Margin = New Padding(3, 4, 3, 4)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(3, 4, 3, 4)
        GroupBox1.Size = New Size(600, 350)
        GroupBox1.TabIndex = 1
        GroupBox1.TabStop = False
        GroupBox1.Text = "Installation Information"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Verdana", 11.0F)
        lblStatus.ForeColor = Color.Green
        lblStatus.Location = New Point(230, 288)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(46, 23)
        lblStatus.TabIndex = 9
        lblStatus.Text = "N/A"
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Verdana", 11.0F)
        Label19.Location = New Point(30, 288)
        Label19.Name = "Label19"
        Label19.Size = New Size(79, 23)
        Label19.TabIndex = 8
        Label19.Text = "Status:"
        ' 
        ' lblInstallationType
        ' 
        lblInstallationType.AutoSize = True
        lblInstallationType.Font = New Font("Verdana", 11.0F)
        lblInstallationType.Location = New Point(230, 231)
        lblInstallationType.Name = "lblInstallationType"
        lblInstallationType.Size = New Size(46, 23)
        lblInstallationType.TabIndex = 7
        lblInstallationType.Text = "N/A"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Verdana", 11.0F)
        Label17.Location = New Point(30, 231)
        Label17.Name = "Label17"
        Label17.Size = New Size(178, 23)
        Label17.TabIndex = 6
        Label17.Text = "Installation Type:"
        ' 
        ' lblLocation
        ' 
        lblLocation.AutoSize = True
        lblLocation.Font = New Font("Verdana", 11.0F)
        lblLocation.Location = New Point(230, 175)
        lblLocation.Name = "lblLocation"
        lblLocation.Size = New Size(46, 23)
        lblLocation.TabIndex = 5
        lblLocation.Text = "N/A"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Verdana", 11.0F)
        Label15.Location = New Point(30, 175)
        Label15.Name = "Label15"
        Label15.Size = New Size(100, 23)
        Label15.TabIndex = 4
        Label15.Text = "Location:"
        ' 
        ' lblInstallationDate
        ' 
        lblInstallationDate.AutoSize = True
        lblInstallationDate.Font = New Font("Verdana", 11.0F)
        lblInstallationDate.Location = New Point(230, 119)
        lblInstallationDate.Name = "lblInstallationDate"
        lblInstallationDate.Size = New Size(46, 23)
        lblInstallationDate.TabIndex = 3
        lblInstallationDate.Text = "N/A"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Verdana", 11.0F)
        Label13.Location = New Point(30, 119)
        Label13.Name = "Label13"
        Label13.Size = New Size(178, 23)
        Label13.TabIndex = 2
        Label13.Text = "Installation Date:"
        ' 
        ' lblInstallationID
        ' 
        lblInstallationID.AutoSize = True
        lblInstallationID.Font = New Font("Verdana", 11.0F)
        lblInstallationID.Location = New Point(230, 62)
        lblInstallationID.Name = "lblInstallationID"
        lblInstallationID.Size = New Size(46, 23)
        lblInstallationID.TabIndex = 1
        lblInstallationID.Text = "N/A"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Verdana", 11.0F)
        Label2.Location = New Point(30, 62)
        Label2.Name = "Label2"
        Label2.Size = New Size(157, 23)
        Label2.TabIndex = 0
        Label2.Text = "Installation ID:"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(lblClientCity)
        GroupBox2.Controls.Add(Label24)
        GroupBox2.Controls.Add(lblClientEmail)
        GroupBox2.Controls.Add(Label22)
        GroupBox2.Controls.Add(lblClientPhone)
        GroupBox2.Controls.Add(Label20)
        GroupBox2.Controls.Add(lblClientName)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Font = New Font("Verdana", 12.0F, FontStyle.Bold)
        GroupBox2.Location = New Point(670, 138)
        GroupBox2.Margin = New Padding(3, 4, 3, 4)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(3, 4, 3, 4)
        GroupBox2.Size = New Size(600, 350)
        GroupBox2.TabIndex = 2
        GroupBox2.TabStop = False
        GroupBox2.Text = "Client Information"
        ' 
        ' lblClientCity
        ' 
        lblClientCity.AutoSize = True
        lblClientCity.Font = New Font("Verdana", 11.0F)
        lblClientCity.Location = New Point(200, 231)
        lblClientCity.Name = "lblClientCity"
        lblClientCity.Size = New Size(46, 23)
        lblClientCity.TabIndex = 7
        lblClientCity.Text = "N/A"
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Font = New Font("Verdana", 11.0F)
        Label24.Location = New Point(30, 231)
        Label24.Name = "Label24"
        Label24.Size = New Size(56, 23)
        Label24.TabIndex = 6
        Label24.Text = "City:"
        ' 
        ' lblClientEmail
        ' 
        lblClientEmail.AutoSize = True
        lblClientEmail.Font = New Font("Verdana", 11.0F)
        lblClientEmail.Location = New Point(200, 175)
        lblClientEmail.Name = "lblClientEmail"
        lblClientEmail.Size = New Size(46, 23)
        lblClientEmail.TabIndex = 5
        lblClientEmail.Text = "N/A"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Verdana", 11.0F)
        Label22.Location = New Point(30, 175)
        Label22.Name = "Label22"
        Label22.Size = New Size(72, 23)
        Label22.TabIndex = 4
        Label22.Text = "Email:"
        ' 
        ' lblClientPhone
        ' 
        lblClientPhone.AutoSize = True
        lblClientPhone.Font = New Font("Verdana", 11.0F)
        lblClientPhone.Location = New Point(200, 119)
        lblClientPhone.Name = "lblClientPhone"
        lblClientPhone.Size = New Size(46, 23)
        lblClientPhone.TabIndex = 3
        lblClientPhone.Text = "N/A"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Verdana", 11.0F)
        Label20.Location = New Point(30, 119)
        Label20.Name = "Label20"
        Label20.Size = New Size(77, 23)
        Label20.TabIndex = 2
        Label20.Text = "Phone:"
        ' 
        ' lblClientName
        ' 
        lblClientName.AutoSize = True
        lblClientName.Font = New Font("Verdana", 11.0F)
        lblClientName.Location = New Point(200, 62)
        lblClientName.Name = "lblClientName"
        lblClientName.Size = New Size(46, 23)
        lblClientName.TabIndex = 1
        lblClientName.Text = "N/A"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Verdana", 11.0F)
        Label4.Location = New Point(30, 62)
        Label4.Name = "Label4"
        Label4.Size = New Size(73, 23)
        Label4.TabIndex = 0
        Label4.Text = "Name:"
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(lblTechnicianSpecialty)
        GroupBox3.Controls.Add(Label28)
        GroupBox3.Controls.Add(lblTechnicianPhone)
        GroupBox3.Controls.Add(Label26)
        GroupBox3.Controls.Add(lblTechnicianName)
        GroupBox3.Controls.Add(Label6)
        GroupBox3.Font = New Font("Verdana", 12.0F, FontStyle.Bold)
        GroupBox3.Location = New Point(1300, 138)
        GroupBox3.Margin = New Padding(3, 4, 3, 4)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(3, 4, 3, 4)
        GroupBox3.Size = New Size(550, 350)
        GroupBox3.TabIndex = 3
        GroupBox3.TabStop = False
        GroupBox3.Text = "Technician Information"
        ' 
        ' lblTechnicianSpecialty
        ' 
        lblTechnicianSpecialty.AutoSize = True
        lblTechnicianSpecialty.Font = New Font("Verdana", 11.0F)
        lblTechnicianSpecialty.Location = New Point(200, 175)
        lblTechnicianSpecialty.Name = "lblTechnicianSpecialty"
        lblTechnicianSpecialty.Size = New Size(46, 23)
        lblTechnicianSpecialty.TabIndex = 5
        lblTechnicianSpecialty.Text = "N/A"
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.Font = New Font("Verdana", 11.0F)
        Label28.Location = New Point(30, 175)
        Label28.Name = "Label28"
        Label28.Size = New Size(106, 23)
        Label28.TabIndex = 4
        Label28.Text = "Specialty:"
        ' 
        ' lblTechnicianPhone
        ' 
        lblTechnicianPhone.AutoSize = True
        lblTechnicianPhone.Font = New Font("Verdana", 11.0F)
        lblTechnicianPhone.Location = New Point(200, 119)
        lblTechnicianPhone.Name = "lblTechnicianPhone"
        lblTechnicianPhone.Size = New Size(46, 23)
        lblTechnicianPhone.TabIndex = 3
        lblTechnicianPhone.Text = "N/A"
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Font = New Font("Verdana", 11.0F)
        Label26.Location = New Point(30, 119)
        Label26.Name = "Label26"
        Label26.Size = New Size(77, 23)
        Label26.TabIndex = 2
        Label26.Text = "Phone:"
        ' 
        ' lblTechnicianName
        ' 
        lblTechnicianName.AutoSize = True
        lblTechnicianName.Font = New Font("Verdana", 11.0F)
        lblTechnicianName.Location = New Point(200, 62)
        lblTechnicianName.Name = "lblTechnicianName"
        lblTechnicianName.Size = New Size(46, 23)
        lblTechnicianName.TabIndex = 1
        lblTechnicianName.Text = "N/A"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Verdana", 11.0F)
        Label6.Location = New Point(30, 62)
        Label6.Name = "Label6"
        Label6.Size = New Size(73, 23)
        Label6.TabIndex = 0
        Label6.Text = "Name:"
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(lblRemarks)
        GroupBox4.Controls.Add(Label35)
        GroupBox4.Controls.Add(lblAssignedTeam)
        GroupBox4.Controls.Add(Label33)
        GroupBox4.Controls.Add(lblWarrantyPeriod)
        GroupBox4.Controls.Add(Label31)
        GroupBox4.Controls.Add(lblTotalCost)
        GroupBox4.Controls.Add(Label29)
        GroupBox4.Controls.Add(lblEndTime)
        GroupBox4.Controls.Add(Label12)
        GroupBox4.Controls.Add(lblStartTime)
        GroupBox4.Controls.Add(Label10)
        GroupBox4.Controls.Add(lblNumberOfDevices)
        GroupBox4.Controls.Add(Label8)
        GroupBox4.Font = New Font("Verdana", 12.0F, FontStyle.Bold)
        GroupBox4.Location = New Point(40, 512)
        GroupBox4.Margin = New Padding(3, 4, 3, 4)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(3, 4, 3, 4)
        GroupBox4.Size = New Size(1810, 250)
        GroupBox4.TabIndex = 4
        GroupBox4.TabStop = False
        GroupBox4.Text = "Additional Details"
        ' 
        ' lblRemarks
        ' 
        lblRemarks.Font = New Font("Verdana", 10.0F)
        lblRemarks.Location = New Point(1050, 119)
        lblRemarks.Name = "lblRemarks"
        lblRemarks.Size = New Size(730, 100)
        lblRemarks.TabIndex = 13
        lblRemarks.Text = "N/A"
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Verdana", 11.0F)
        Label35.Location = New Point(1050, 62)
        Label35.Name = "Label35"
        Label35.Size = New Size(101, 23)
        Label35.TabIndex = 12
        Label35.Text = "Remarks:"
        ' 
        ' lblAssignedTeam
        ' 
        lblAssignedTeam.AutoSize = True
        lblAssignedTeam.Font = New Font("Verdana", 11.0F)
        lblAssignedTeam.Location = New Point(850, 175)
        lblAssignedTeam.Name = "lblAssignedTeam"
        lblAssignedTeam.Size = New Size(46, 23)
        lblAssignedTeam.TabIndex = 11
        lblAssignedTeam.Text = "N/A"
        ' 
        ' Label33
        ' 
        Label33.AutoSize = True
        Label33.Font = New Font("Verdana", 11.0F)
        Label33.Location = New Point(640, 175)
        Label33.Name = "Label33"
        Label33.Size = New Size(162, 23)
        Label33.TabIndex = 10
        Label33.Text = "Assigned Team:"
        ' 
        ' lblWarrantyPeriod
        ' 
        lblWarrantyPeriod.AutoSize = True
        lblWarrantyPeriod.Font = New Font("Verdana", 11.0F)
        lblWarrantyPeriod.Location = New Point(850, 119)
        lblWarrantyPeriod.Name = "lblWarrantyPeriod"
        lblWarrantyPeriod.Size = New Size(46, 23)
        lblWarrantyPeriod.TabIndex = 9
        lblWarrantyPeriod.Text = "N/A"
        ' 
        ' Label31
        ' 
        Label31.AutoSize = True
        Label31.Font = New Font("Verdana", 11.0F)
        Label31.Location = New Point(640, 119)
        Label31.Name = "Label31"
        Label31.Size = New Size(172, 23)
        Label31.TabIndex = 8
        Label31.Text = "Warranty Period:"
        ' 
        ' lblTotalCost
        ' 
        lblTotalCost.AutoSize = True
        lblTotalCost.Font = New Font("Verdana", 11.0F)
        lblTotalCost.Location = New Point(850, 62)
        lblTotalCost.Name = "lblTotalCost"
        lblTotalCost.Size = New Size(46, 23)
        lblTotalCost.TabIndex = 7
        lblTotalCost.Text = "N/A"
        ' 
        ' Label29
        ' 
        Label29.AutoSize = True
        Label29.Font = New Font("Verdana", 11.0F)
        Label29.Location = New Point(640, 62)
        Label29.Name = "Label29"
        Label29.Size = New Size(114, 23)
        Label29.TabIndex = 6
        Label29.Text = "Total Cost:"
        ' 
        ' lblEndTime
        ' 
        lblEndTime.AutoSize = True
        lblEndTime.Font = New Font("Verdana", 11.0F)
        lblEndTime.Location = New Point(270, 175)
        lblEndTime.Name = "lblEndTime"
        lblEndTime.Size = New Size(46, 23)
        lblEndTime.TabIndex = 5
        lblEndTime.Text = "N/A"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Verdana", 11.0F)
        Label12.Location = New Point(30, 175)
        Label12.Name = "Label12"
        Label12.Size = New Size(109, 23)
        Label12.TabIndex = 4
        Label12.Text = "End Time:"
        ' 
        ' lblStartTime
        ' 
        lblStartTime.AutoSize = True
        lblStartTime.Font = New Font("Verdana", 11.0F)
        lblStartTime.Location = New Point(270, 119)
        lblStartTime.Name = "lblStartTime"
        lblStartTime.Size = New Size(46, 23)
        lblStartTime.TabIndex = 3
        lblStartTime.Text = "N/A"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Verdana", 11.0F)
        Label10.Location = New Point(30, 119)
        Label10.Name = "Label10"
        Label10.Size = New Size(119, 23)
        Label10.TabIndex = 2
        Label10.Text = "Start Time:"
        ' 
        ' lblNumberOfDevices
        ' 
        lblNumberOfDevices.AutoSize = True
        lblNumberOfDevices.Font = New Font("Verdana", 11.0F)
        lblNumberOfDevices.Location = New Point(270, 62)
        lblNumberOfDevices.Name = "lblNumberOfDevices"
        lblNumberOfDevices.Size = New Size(46, 23)
        lblNumberOfDevices.TabIndex = 1
        lblNumberOfDevices.Text = "N/A"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Verdana", 11.0F)
        Label8.Location = New Point(30, 62)
        Label8.Name = "Label8"
        Label8.Size = New Size(201, 23)
        Label8.TabIndex = 0
        Label8.Text = "Number of Devices:"
        ' 
        ' GroupBox5
        ' 
        GroupBox5.Controls.Add(DataGridView1)
        GroupBox5.Font = New Font("Verdana", 12.0F, FontStyle.Bold)
        GroupBox5.Location = New Point(40, 788)
        GroupBox5.Margin = New Padding(3, 4, 3, 4)
        GroupBox5.Name = "GroupBox5"
        GroupBox5.Padding = New Padding(3, 4, 3, 4)
        GroupBox5.Size = New Size(900, 375)
        GroupBox5.TabIndex = 5
        GroupBox5.TabStop = False
        GroupBox5.Text = "Installed Devices"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {DeviceID, DeviceType, DeviceBrand, DeviceModel, DeviceSerialNumber})
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.Location = New Point(3, 29)
        DataGridView1.Margin = New Padding(3, 4, 3, 4)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.Size = New Size(894, 342)
        DataGridView1.TabIndex = 0
        ' 
        ' DeviceID
        ' 
        DeviceID.HeaderText = "Device ID"
        DeviceID.MinimumWidth = 6
        DeviceID.Name = "DeviceID"
        DeviceID.ReadOnly = True
        ' 
        ' DeviceType
        ' 
        DeviceType.HeaderText = "Type"
        DeviceType.MinimumWidth = 6
        DeviceType.Name = "DeviceType"
        DeviceType.ReadOnly = True
        ' 
        ' DeviceBrand
        ' 
        DeviceBrand.HeaderText = "Brand"
        DeviceBrand.MinimumWidth = 6
        DeviceBrand.Name = "DeviceBrand"
        DeviceBrand.ReadOnly = True
        ' 
        ' DeviceModel
        ' 
        DeviceModel.HeaderText = "Model"
        DeviceModel.MinimumWidth = 6
        DeviceModel.Name = "DeviceModel"
        DeviceModel.ReadOnly = True
        ' 
        ' DeviceSerialNumber
        ' 
        DeviceSerialNumber.HeaderText = "Serial Number"
        DeviceSerialNumber.MinimumWidth = 6
        DeviceSerialNumber.Name = "DeviceSerialNumber"
        DeviceSerialNumber.ReadOnly = True
        ' 
        ' GroupBox6
        ' 
        GroupBox6.Controls.Add(DataGridView2)
        GroupBox6.Font = New Font("Verdana", 12.0F, FontStyle.Bold)
        GroupBox6.Location = New Point(960, 788)
        GroupBox6.Margin = New Padding(3, 4, 3, 4)
        GroupBox6.Name = "GroupBox6"
        GroupBox6.Padding = New Padding(3, 4, 3, 4)
        GroupBox6.Size = New Size(890, 375)
        GroupBox6.TabIndex = 6
        GroupBox6.TabStop = False
        GroupBox6.Text = "Maintenance History"
        ' 
        ' DataGridView2
        ' 
        DataGridView2.AllowUserToAddRows = False
        DataGridView2.AllowUserToDeleteRows = False
        DataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView2.Columns.AddRange(New DataGridViewColumn() {MaintenanceID, MaintenanceDate, MaintenanceType, MaintenanceStatus})
        DataGridView2.Dock = DockStyle.Fill
        DataGridView2.Location = New Point(3, 29)
        DataGridView2.Margin = New Padding(3, 4, 3, 4)
        DataGridView2.Name = "DataGridView2"
        DataGridView2.ReadOnly = True
        DataGridView2.RowHeadersWidth = 51
        DataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView2.Size = New Size(884, 342)
        DataGridView2.TabIndex = 0
        ' 
        ' MaintenanceID
        ' 
        MaintenanceID.HeaderText = "Maintenance ID"
        MaintenanceID.MinimumWidth = 6
        MaintenanceID.Name = "MaintenanceID"
        MaintenanceID.ReadOnly = True
        ' 
        ' MaintenanceDate
        ' 
        MaintenanceDate.HeaderText = "Date"
        MaintenanceDate.MinimumWidth = 6
        MaintenanceDate.Name = "MaintenanceDate"
        MaintenanceDate.ReadOnly = True
        ' 
        ' MaintenanceType
        ' 
        MaintenanceType.HeaderText = "Type"
        MaintenanceType.MinimumWidth = 6
        MaintenanceType.Name = "MaintenanceType"
        MaintenanceType.ReadOnly = True
        ' 
        ' MaintenanceStatus
        ' 
        MaintenanceStatus.HeaderText = "Status"
        MaintenanceStatus.MinimumWidth = 6
        MaintenanceStatus.Name = "MaintenanceStatus"
        MaintenanceStatus.ReadOnly = True
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.MidnightBlue
        btnEdit.Font = New Font("Verdana", 14.0F, FontStyle.Bold)
        btnEdit.ForeColor = Color.White
        btnEdit.Location = New Point(40, 1200)
        btnEdit.Margin = New Padding(3, 4, 3, 4)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(200, 75)
        btnEdit.TabIndex = 7
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnClose
        ' 
        btnClose.BackColor = Color.Gray
        btnClose.Font = New Font("Verdana", 14.0F, FontStyle.Bold)
        btnClose.ForeColor = Color.White
        btnClose.Location = New Point(1650, 1200)
        btnClose.Margin = New Padding(3, 4, 3, 4)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(200, 75)
        btnClose.TabIndex = 8
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.Green
        btnPrint.Font = New Font("Verdana", 14.0F, FontStyle.Bold)
        btnPrint.ForeColor = Color.White
        btnPrint.Location = New Point(280, 1200)
        btnPrint.Margin = New Padding(3, 4, 3, 4)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(200, 75)
        btnPrint.TabIndex = 9
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' btnViewMaintenance
        ' 
        btnViewMaintenance.BackColor = Color.DarkOrange
        btnViewMaintenance.Font = New Font("Verdana", 14.0F, FontStyle.Bold)
        btnViewMaintenance.ForeColor = Color.White
        btnViewMaintenance.Location = New Point(520, 1200)
        btnViewMaintenance.Margin = New Padding(3, 4, 3, 4)
        btnViewMaintenance.Name = "btnViewMaintenance"
        btnViewMaintenance.Size = New Size(320, 75)
        btnViewMaintenance.TabIndex = 10
        btnViewMaintenance.Text = "View Maintenance"
        btnViewMaintenance.UseVisualStyleBackColor = False
        ' 
        ' Admin_INSTALLATIONS_ViewDetails
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1902, 1055)
        Controls.Add(btnViewMaintenance)
        Controls.Add(btnPrint)
        Controls.Add(btnClose)
        Controls.Add(btnEdit)
        Controls.Add(GroupBox6)
        Controls.Add(GroupBox5)
        Controls.Add(GroupBox4)
        Controls.Add(GroupBox3)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        Name = "Admin_INSTALLATIONS_ViewDetails"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Installation Details"
        WindowState = FormWindowState.Maximized
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        GroupBox5.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox6.ResumeLayout(False)
        CType(DataGridView2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblInstallationID As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents lblInstallationType As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents lblLocation As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents lblInstallationDate As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lblClientCity As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents lblClientEmail As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents lblClientPhone As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents lblClientName As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents lblTechnicianSpecialty As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents lblTechnicianPhone As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents lblTechnicianName As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents lblNumberOfDevices As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblRemarks As Label
    Friend WithEvents Label35 As Label
    Friend WithEvents lblAssignedTeam As Label
    Friend WithEvents Label33 As Label
    Friend WithEvents lblWarrantyPeriod As Label
    Friend WithEvents Label31 As Label
    Friend WithEvents lblTotalCost As Label
    Friend WithEvents Label29 As Label
    Friend WithEvents lblEndTime As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents lblStartTime As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents GroupBox6 As GroupBox
    Friend WithEvents DataGridView2 As DataGridView
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnViewMaintenance As Button
    Friend WithEvents DeviceID As DataGridViewTextBoxColumn
    Friend WithEvents DeviceType As DataGridViewTextBoxColumn
    Friend WithEvents DeviceBrand As DataGridViewTextBoxColumn
    Friend WithEvents DeviceModel As DataGridViewTextBoxColumn
    Friend WithEvents DeviceSerialNumber As DataGridViewTextBoxColumn
    Friend WithEvents MaintenanceID As DataGridViewTextBoxColumn
    Friend WithEvents MaintenanceDate As DataGridViewTextBoxColumn
    Friend WithEvents MaintenanceType As DataGridViewTextBoxColumn
    Friend WithEvents MaintenanceStatus As DataGridViewTextBoxColumn
End Class