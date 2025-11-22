<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Admin_SERVICEREQUESTS
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Admin_SERVICEREQUESTS))
        Label1 = New Label()
        TextBox1 = New TextBox()
        DataGridView1 = New DataGridView()
        adminServiceRequestsRequestID = New DataGridViewTextBoxColumn()
        adminServiceRequestsClientID = New DataGridViewTextBoxColumn()
        adminServiceRequestsTechnicianID = New DataGridViewTextBoxColumn()
        adminServiceRequestsRequestDate = New DataGridViewTextBoxColumn()
        adminServiceRequestsRequestType = New DataGridViewTextBoxColumn()
        adminServiceRequestStatus = New DataGridViewTextBoxColumn()
        adminServiceRequestsPriorityLevel = New DataGridViewTextBoxColumn()
        adminServiceRequestsScheduleDate = New DataGridViewTextBoxColumn()
        adminServiceRequestsCompletionDate = New DataGridViewTextBoxColumn()
        Label2 = New Label()
        ComboBox1 = New ComboBox()
        adminServiceRequestsDelete = New Button()
        adminServiceRequestsEdit = New Button()
        adminServiceRequestsAdd = New Button()
        adminServiceRequestsViewDetails = New Button()
        adminServiceRequestsAssign = New Button()
        Button12 = New Button()
        Panel1 = New Panel()
        PictureBox11 = New PictureBox()
        PictureBox12 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox10 = New PictureBox()
        btnElectricalDevices = New Button()
        PictureBox4 = New PictureBox()
        PictureBox5 = New PictureBox()
        PictureBox6 = New PictureBox()
        PictureBox7 = New PictureBox()
        PictureBox8 = New PictureBox()
        PictureBox9 = New PictureBox()
        btnDashboard = New Button()
        btnSurveillanceCamera = New Button()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        btnClients = New Button()
        btnTechnician = New Button()
        btnInstallations = New Button()
        btnMaintenanceLogs = New Button()
        btnLogout = New Button()
        btnSettings = New Button()
        btnReports = New Button()
        btnServiceRequests = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(PictureBox11, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox12, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox10, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox9, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Verdana", 48F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(391, 25)
        Label1.Name = "Label1"
        Label1.Size = New Size(1185, 97)
        Label1.TabIndex = 7
        Label1.Text = "Manage Service Requests"
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Verdana", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox1.ForeColor = Color.DimGray
        TextBox1.Location = New Point(413, 131)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(401, 56)
        TextBox1.TabIndex = 8
        TextBox1.Text = "Search"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {adminServiceRequestsRequestID, adminServiceRequestsClientID, adminServiceRequestsTechnicianID, adminServiceRequestsRequestDate, adminServiceRequestsRequestType, adminServiceRequestStatus, adminServiceRequestsPriorityLevel, adminServiceRequestsScheduleDate, adminServiceRequestsCompletionDate})
        DataGridView1.Location = New Point(413, 205)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(1469, 705)
        DataGridView1.TabIndex = 10
        ' 
        ' adminServiceRequestsRequestID
        ' 
        adminServiceRequestsRequestID.HeaderText = "Request ID"
        adminServiceRequestsRequestID.MinimumWidth = 6
        adminServiceRequestsRequestID.Name = "adminServiceRequestsRequestID"
        adminServiceRequestsRequestID.ReadOnly = True
        ' 
        ' adminServiceRequestsClientID
        ' 
        adminServiceRequestsClientID.HeaderText = "Client ID"
        adminServiceRequestsClientID.MinimumWidth = 6
        adminServiceRequestsClientID.Name = "adminServiceRequestsClientID"
        adminServiceRequestsClientID.ReadOnly = True
        ' 
        ' adminServiceRequestsTechnicianID
        ' 
        adminServiceRequestsTechnicianID.HeaderText = "Technician ID"
        adminServiceRequestsTechnicianID.MinimumWidth = 6
        adminServiceRequestsTechnicianID.Name = "adminServiceRequestsTechnicianID"
        adminServiceRequestsTechnicianID.ReadOnly = True
        ' 
        ' adminServiceRequestsRequestDate
        ' 
        adminServiceRequestsRequestDate.HeaderText = "Request Date"
        adminServiceRequestsRequestDate.MinimumWidth = 6
        adminServiceRequestsRequestDate.Name = "adminServiceRequestsRequestDate"
        adminServiceRequestsRequestDate.ReadOnly = True
        ' 
        ' adminServiceRequestsRequestType
        ' 
        adminServiceRequestsRequestType.HeaderText = "Request Type"
        adminServiceRequestsRequestType.MinimumWidth = 6
        adminServiceRequestsRequestType.Name = "adminServiceRequestsRequestType"
        adminServiceRequestsRequestType.ReadOnly = True
        ' 
        ' adminServiceRequestStatus
        ' 
        adminServiceRequestStatus.HeaderText = "Status"
        adminServiceRequestStatus.MinimumWidth = 6
        adminServiceRequestStatus.Name = "adminServiceRequestStatus"
        adminServiceRequestStatus.ReadOnly = True
        ' 
        ' adminServiceRequestsPriorityLevel
        ' 
        adminServiceRequestsPriorityLevel.HeaderText = "Priority Level"
        adminServiceRequestsPriorityLevel.MinimumWidth = 6
        adminServiceRequestsPriorityLevel.Name = "adminServiceRequestsPriorityLevel"
        adminServiceRequestsPriorityLevel.ReadOnly = True
        ' 
        ' adminServiceRequestsScheduleDate
        ' 
        adminServiceRequestsScheduleDate.HeaderText = "Schedule Date"
        adminServiceRequestsScheduleDate.MinimumWidth = 6
        adminServiceRequestsScheduleDate.Name = "adminServiceRequestsScheduleDate"
        adminServiceRequestsScheduleDate.ReadOnly = True
        ' 
        ' adminServiceRequestsCompletionDate
        ' 
        adminServiceRequestsCompletionDate.HeaderText = "Completion Date"
        adminServiceRequestsCompletionDate.MinimumWidth = 6
        adminServiceRequestsCompletionDate.Name = "adminServiceRequestsCompletionDate"
        adminServiceRequestsCompletionDate.ReadOnly = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Verdana", 24F)
        Label2.Location = New Point(1292, 131)
        Label2.Name = "Label2"
        Label2.Size = New Size(330, 48)
        Label2.TabIndex = 11
        Label2.Text = "Filter by Status"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.Font = New Font("Verdana", 24F)
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(1628, 128)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(254, 56)
        ComboBox1.TabIndex = 12
        ComboBox1.Text = "All"
        ' 
        ' adminServiceRequestsDelete
        ' 
        adminServiceRequestsDelete.BackColor = Color.MidnightBlue
        adminServiceRequestsDelete.Font = New Font("Verdana", 24F, FontStyle.Bold)
        adminServiceRequestsDelete.ForeColor = Color.White
        adminServiceRequestsDelete.Location = New Point(920, 942)
        adminServiceRequestsDelete.Name = "adminServiceRequestsDelete"
        adminServiceRequestsDelete.Size = New Size(231, 65)
        adminServiceRequestsDelete.TabIndex = 15
        adminServiceRequestsDelete.Text = "Delete"
        adminServiceRequestsDelete.UseVisualStyleBackColor = False
        ' 
        ' adminServiceRequestsEdit
        ' 
        adminServiceRequestsEdit.BackColor = Color.MidnightBlue
        adminServiceRequestsEdit.Font = New Font("Verdana", 24F, FontStyle.Bold)
        adminServiceRequestsEdit.ForeColor = Color.White
        adminServiceRequestsEdit.Location = New Point(678, 942)
        adminServiceRequestsEdit.Name = "adminServiceRequestsEdit"
        adminServiceRequestsEdit.Size = New Size(173, 65)
        adminServiceRequestsEdit.TabIndex = 14
        adminServiceRequestsEdit.Text = "Edit"
        adminServiceRequestsEdit.UseVisualStyleBackColor = False
        ' 
        ' adminServiceRequestsAdd
        ' 
        adminServiceRequestsAdd.BackColor = Color.MidnightBlue
        adminServiceRequestsAdd.Font = New Font("Verdana", 24F, FontStyle.Bold)
        adminServiceRequestsAdd.ForeColor = Color.White
        adminServiceRequestsAdd.Location = New Point(415, 942)
        adminServiceRequestsAdd.Name = "adminServiceRequestsAdd"
        adminServiceRequestsAdd.Size = New Size(186, 65)
        adminServiceRequestsAdd.TabIndex = 13
        adminServiceRequestsAdd.Text = "Add"
        adminServiceRequestsAdd.UseVisualStyleBackColor = False
        ' 
        ' adminServiceRequestsViewDetails
        ' 
        adminServiceRequestsViewDetails.BackColor = Color.MidnightBlue
        adminServiceRequestsViewDetails.Font = New Font("Verdana", 24F, FontStyle.Bold)
        adminServiceRequestsViewDetails.ForeColor = Color.White
        adminServiceRequestsViewDetails.Location = New Point(1527, 942)
        adminServiceRequestsViewDetails.Name = "adminServiceRequestsViewDetails"
        adminServiceRequestsViewDetails.Size = New Size(357, 65)
        adminServiceRequestsViewDetails.TabIndex = 17
        adminServiceRequestsViewDetails.Text = "View Details"
        adminServiceRequestsViewDetails.UseVisualStyleBackColor = False
        ' 
        ' adminServiceRequestsAssign
        ' 
        adminServiceRequestsAssign.BackColor = Color.MidnightBlue
        adminServiceRequestsAssign.Font = New Font("Verdana", 24F, FontStyle.Bold)
        adminServiceRequestsAssign.ForeColor = Color.White
        adminServiceRequestsAssign.Location = New Point(1214, 942)
        adminServiceRequestsAssign.Name = "adminServiceRequestsAssign"
        adminServiceRequestsAssign.Size = New Size(254, 65)
        adminServiceRequestsAssign.TabIndex = 16
        adminServiceRequestsAssign.Text = "Assign"
        adminServiceRequestsAssign.UseVisualStyleBackColor = False
        ' 
        ' Button12
        ' 
        Button12.BackgroundImage = CType(resources.GetObject("Button12.BackgroundImage"), Image)
        Button12.BackgroundImageLayout = ImageLayout.Stretch
        Button12.Location = New Point(829, 125)
        Button12.Name = "Button12"
        Button12.Size = New Size(65, 62)
        Button12.TabIndex = 18
        Button12.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.MidnightBlue
        Panel1.Controls.Add(PictureBox11)
        Panel1.Controls.Add(PictureBox12)
        Panel1.Controls.Add(PictureBox3)
        Panel1.Controls.Add(PictureBox10)
        Panel1.Controls.Add(btnElectricalDevices)
        Panel1.Controls.Add(PictureBox4)
        Panel1.Controls.Add(PictureBox5)
        Panel1.Controls.Add(PictureBox6)
        Panel1.Controls.Add(PictureBox7)
        Panel1.Controls.Add(PictureBox8)
        Panel1.Controls.Add(PictureBox9)
        Panel1.Controls.Add(btnDashboard)
        Panel1.Controls.Add(btnSurveillanceCamera)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Controls.Add(PictureBox2)
        Panel1.Controls.Add(btnClients)
        Panel1.Controls.Add(btnTechnician)
        Panel1.Controls.Add(btnInstallations)
        Panel1.Controls.Add(btnMaintenanceLogs)
        Panel1.Controls.Add(btnLogout)
        Panel1.Controls.Add(btnSettings)
        Panel1.Controls.Add(btnReports)
        Panel1.Controls.Add(btnServiceRequests)
        Panel1.Font = New Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Panel1.Location = New Point(1, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(365, 1039)
        Panel1.TabIndex = 19
        ' 
        ' PictureBox11
        ' 
        PictureBox11.Image = CType(resources.GetObject("PictureBox11.Image"), Image)
        PictureBox11.Location = New Point(23, 501)
        PictureBox11.Name = "PictureBox11"
        PictureBox11.Size = New Size(57, 52)
        PictureBox11.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox11.TabIndex = 4
        PictureBox11.TabStop = False
        ' 
        ' PictureBox12
        ' 
        PictureBox12.Image = CType(resources.GetObject("PictureBox12.Image"), Image)
        PictureBox12.Location = New Point(23, 425)
        PictureBox12.Name = "PictureBox12"
        PictureBox12.Size = New Size(57, 52)
        PictureBox12.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox12.TabIndex = 5
        PictureBox12.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(23, 277)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(57, 52)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 3
        PictureBox3.TabStop = False
        ' 
        ' PictureBox10
        ' 
        PictureBox10.Image = CType(resources.GetObject("PictureBox10.Image"), Image)
        PictureBox10.Location = New Point(23, 956)
        PictureBox10.Name = "PictureBox10"
        PictureBox10.Size = New Size(57, 52)
        PictureBox10.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox10.TabIndex = 4
        PictureBox10.TabStop = False
        ' 
        ' btnElectricalDevices
        ' 
        btnElectricalDevices.BackColor = Color.MidnightBlue
        btnElectricalDevices.Font = New Font("Verdana", 13.8F)
        btnElectricalDevices.ForeColor = Color.White
        btnElectricalDevices.Location = New Point(86, 500)
        btnElectricalDevices.Name = "btnElectricalDevices"
        btnElectricalDevices.Size = New Size(222, 53)
        btnElectricalDevices.TabIndex = 8
        btnElectricalDevices.Text = "Electrical Devices"
        btnElectricalDevices.UseVisualStyleBackColor = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(23, 350)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(57, 52)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 6
        PictureBox4.TabStop = False
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(23, 578)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(57, 52)
        PictureBox5.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox5.TabIndex = 4
        PictureBox5.TabStop = False
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = CType(resources.GetObject("PictureBox6.Image"), Image)
        PictureBox6.Location = New Point(23, 656)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(57, 52)
        PictureBox6.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox6.TabIndex = 4
        PictureBox6.TabStop = False
        ' 
        ' PictureBox7
        ' 
        PictureBox7.Image = CType(resources.GetObject("PictureBox7.Image"), Image)
        PictureBox7.Location = New Point(23, 732)
        PictureBox7.Name = "PictureBox7"
        PictureBox7.Size = New Size(57, 52)
        PictureBox7.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox7.TabIndex = 4
        PictureBox7.TabStop = False
        ' 
        ' PictureBox8
        ' 
        PictureBox8.Image = CType(resources.GetObject("PictureBox8.Image"), Image)
        PictureBox8.Location = New Point(23, 809)
        PictureBox8.Name = "PictureBox8"
        PictureBox8.Size = New Size(57, 52)
        PictureBox8.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox8.TabIndex = 4
        PictureBox8.TabStop = False
        ' 
        ' PictureBox9
        ' 
        PictureBox9.Image = CType(resources.GetObject("PictureBox9.Image"), Image)
        PictureBox9.Location = New Point(23, 886)
        PictureBox9.Name = "PictureBox9"
        PictureBox9.Size = New Size(57, 52)
        PictureBox9.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox9.TabIndex = 4
        PictureBox9.TabStop = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.Transparent
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Verdana", 13.8F)
        btnDashboard.ForeColor = Color.White
        btnDashboard.Location = New Point(86, 205)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(148, 52)
        btnDashboard.TabIndex = 2
        btnDashboard.Text = "Dashboard"
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' btnSurveillanceCamera
        ' 
        btnSurveillanceCamera.BackColor = Color.MidnightBlue
        btnSurveillanceCamera.Font = New Font("Verdana", 13.8F)
        btnSurveillanceCamera.ForeColor = Color.White
        btnSurveillanceCamera.Location = New Point(86, 424)
        btnSurveillanceCamera.Name = "btnSurveillanceCamera"
        btnSurveillanceCamera.Size = New Size(266, 53)
        btnSurveillanceCamera.TabIndex = 7
        btnSurveillanceCamera.Text = "Surveillance Camera"
        btnSurveillanceCamera.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(11, 12)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(341, 110)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 2
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(23, 205)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(57, 52)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 2
        PictureBox2.TabStop = False
        ' 
        ' btnClients
        ' 
        btnClients.BackColor = Color.MidnightBlue
        btnClients.Font = New Font("Verdana", 13.8F)
        btnClients.ForeColor = Color.White
        btnClients.Location = New Point(86, 277)
        btnClients.Name = "btnClients"
        btnClients.Size = New Size(100, 52)
        btnClients.TabIndex = 4
        btnClients.Text = "Clients"
        btnClients.UseVisualStyleBackColor = False
        ' 
        ' btnTechnician
        ' 
        btnTechnician.BackColor = Color.MidnightBlue
        btnTechnician.Font = New Font("Verdana", 13.8F)
        btnTechnician.ForeColor = Color.White
        btnTechnician.Location = New Point(86, 350)
        btnTechnician.Name = "btnTechnician"
        btnTechnician.Size = New Size(156, 52)
        btnTechnician.TabIndex = 3
        btnTechnician.Text = "Technicians"
        btnTechnician.UseVisualStyleBackColor = False
        ' 
        ' btnInstallations
        ' 
        btnInstallations.BackColor = Color.MidnightBlue
        btnInstallations.Font = New Font("Verdana", 13.8F)
        btnInstallations.ForeColor = Color.White
        btnInstallations.Location = New Point(86, 578)
        btnInstallations.Name = "btnInstallations"
        btnInstallations.Size = New Size(164, 53)
        btnInstallations.TabIndex = 3
        btnInstallations.Text = "Installations"
        btnInstallations.UseVisualStyleBackColor = False
        ' 
        ' btnMaintenanceLogs
        ' 
        btnMaintenanceLogs.BackColor = Color.MidnightBlue
        btnMaintenanceLogs.Font = New Font("Verdana", 13.8F)
        btnMaintenanceLogs.ForeColor = Color.White
        btnMaintenanceLogs.Location = New Point(86, 655)
        btnMaintenanceLogs.Name = "btnMaintenanceLogs"
        btnMaintenanceLogs.Size = New Size(230, 53)
        btnMaintenanceLogs.TabIndex = 3
        btnMaintenanceLogs.Text = "Maintenance Logs"
        btnMaintenanceLogs.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.MidnightBlue
        btnLogout.Font = New Font("Verdana", 13.8F)
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(86, 955)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(109, 53)
        btnLogout.TabIndex = 5
        btnLogout.Text = "Log out"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnSettings
        ' 
        btnSettings.BackColor = Color.MidnightBlue
        btnSettings.Font = New Font("Verdana", 13.8F)
        btnSettings.ForeColor = Color.White
        btnSettings.Location = New Point(86, 885)
        btnSettings.Name = "btnSettings"
        btnSettings.Size = New Size(121, 53)
        btnSettings.TabIndex = 3
        btnSettings.Text = "Settings"
        btnSettings.UseVisualStyleBackColor = False
        ' 
        ' btnReports
        ' 
        btnReports.BackColor = Color.MidnightBlue
        btnReports.Font = New Font("Verdana", 13.8F)
        btnReports.ForeColor = Color.White
        btnReports.Location = New Point(86, 808)
        btnReports.Name = "btnReports"
        btnReports.Size = New Size(109, 53)
        btnReports.TabIndex = 3
        btnReports.Text = "Reports"
        btnReports.UseVisualStyleBackColor = False
        ' 
        ' btnServiceRequests
        ' 
        btnServiceRequests.BackColor = Color.MidnightBlue
        btnServiceRequests.Font = New Font("Verdana", 13.8F)
        btnServiceRequests.ForeColor = Color.White
        btnServiceRequests.Location = New Point(86, 732)
        btnServiceRequests.Name = "btnServiceRequests"
        btnServiceRequests.Size = New Size(230, 53)
        btnServiceRequests.TabIndex = 3
        btnServiceRequests.Text = "Service Requests"
        btnServiceRequests.UseVisualStyleBackColor = False
        ' 
        ' Admin_SERVICEREQUESTS
        ' 
        AutoScaleDimensions = New SizeF(9F, 18F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1902, 1033)
        Controls.Add(Panel1)
        Controls.Add(Button12)
        Controls.Add(adminServiceRequestsViewDetails)
        Controls.Add(adminServiceRequestsAssign)
        Controls.Add(adminServiceRequestsDelete)
        Controls.Add(adminServiceRequestsEdit)
        Controls.Add(adminServiceRequestsAdd)
        Controls.Add(ComboBox1)
        Controls.Add(Label2)
        Controls.Add(DataGridView1)
        Controls.Add(TextBox1)
        Controls.Add(Label1)
        Font = New Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Name = "Admin_SERVICEREQUESTS"
        Text = "Admin_SERVICEREQUESTS"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        CType(PictureBox11, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox12, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox10, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox9, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents adminServiceRequestsDelete As Button
    Friend WithEvents adminServiceRequestsEdit As Button
    Friend WithEvents adminServiceRequestsAdd As Button
    Friend WithEvents adminServiceRequestsViewDetails As Button
    Friend WithEvents adminServiceRequestsAssign As Button
    Friend WithEvents Button12 As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox11 As PictureBox
    Friend WithEvents PictureBox12 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox10 As PictureBox
    Friend WithEvents btnElectricalDevices As Button
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents PictureBox9 As PictureBox
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnSurveillanceCamera As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents btnClients As Button
    Friend WithEvents btnTechnician As Button
    Friend WithEvents btnInstallations As Button
    Friend WithEvents btnMaintenanceLogs As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnSettings As Button
    Friend WithEvents btnReports As Button
    Friend WithEvents btnServiceRequests As Button
    Friend WithEvents adminServiceRequestsRequestID As DataGridViewTextBoxColumn
    Friend WithEvents adminServiceRequestsClientID As DataGridViewTextBoxColumn
    Friend WithEvents adminServiceRequestsTechnicianID As DataGridViewTextBoxColumn
    Friend WithEvents adminServiceRequestsRequestDate As DataGridViewTextBoxColumn
    Friend WithEvents adminServiceRequestsRequestType As DataGridViewTextBoxColumn
    Friend WithEvents adminServiceRequestStatus As DataGridViewTextBoxColumn
    Friend WithEvents adminServiceRequestsPriorityLevel As DataGridViewTextBoxColumn
    Friend WithEvents adminServiceRequestsScheduleDate As DataGridViewTextBoxColumn
    Friend WithEvents adminServiceRequestsCompletionDate As DataGridViewTextBoxColumn
End Class
