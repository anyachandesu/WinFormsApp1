<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Admin_INSTALLATIONS_Add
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
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        txtInstallationID = New TextBox()
        cboClient = New ComboBox()
        cboTechnician = New ComboBox()
        dtpInstallationDate = New DateTimePicker()
        txtLocation = New TextBox()
        cboInstallationType = New ComboBox()
        numNumberOfDevices = New NumericUpDown()
        cboStatus = New ComboBox()
        dtpStartTime = New DateTimePicker()
        dtpEndTime = New DateTimePicker()
        txtTotalCost = New TextBox()
        txtWarrantyPeriod = New TextBox()
        txtAssignedTeam = New TextBox()
        txtRemarks = New TextBox()
        btnSave = New Button()
        btnClear = New Button()
        btnCancel = New Button()
        Label13 = New Label()
        Label14 = New Label()
        CType(numNumberOfDevices, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Verdana", 28.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(30, 38)
        Label1.Name = "Label1"
        Label1.Size = New Size(580, 57)
        Label1.TabIndex = 0
        Label1.Text = "Add New Installation"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Verdana", 12.0F)
        Label2.Location = New Point(40, 150)
        Label2.Name = "Label2"
        Label2.Size = New Size(156, 25)
        Label2.TabIndex = 1
        Label2.Text = "Installation ID"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Verdana", 12.0F)
        Label3.Location = New Point(40, 212)
        Label3.Name = "Label3"
        Label3.Size = New Size(91, 25)
        Label3.TabIndex = 2
        Label3.Text = "Client *"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Verdana", 12.0F)
        Label4.Location = New Point(40, 275)
        Label4.Name = "Label4"
        Label4.Size = New Size(137, 25)
        Label4.TabIndex = 3
        Label4.Text = "Technician *"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Verdana", 12.0F)
        Label5.Location = New Point(40, 338)
        Label5.Name = "Label5"
        Label5.Size = New Size(200, 25)
        Label5.TabIndex = 4
        Label5.Text = "Installation Date *"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Verdana", 12.0F)
        Label6.Location = New Point(40, 400)
        Label6.Name = "Label6"
        Label6.Size = New Size(116, 25)
        Label6.TabIndex = 5
        Label6.Text = "Location *"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Verdana", 12.0F)
        Label7.Location = New Point(40, 462)
        Label7.Name = "Label7"
        Label7.Size = New Size(199, 25)
        Label7.TabIndex = 6
        Label7.Text = "Installation Type *"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Verdana", 12.0F)
        Label8.Location = New Point(40, 525)
        Label8.Name = "Label8"
        Label8.Size = New Size(202, 25)
        Label8.TabIndex = 7
        Label8.Text = "Number of Devices"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Verdana", 12.0F)
        Label9.Location = New Point(40, 588)
        Label9.Name = "Label9"
        Label9.Size = New Size(97, 25)
        Label9.TabIndex = 8
        Label9.Text = "Status *"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Verdana", 12.0F)
        Label10.Location = New Point(640, 150)
        Label10.Name = "Label10"
        Label10.Size = New Size(119, 25)
        Label10.TabIndex = 9
        Label10.Text = "Start Time"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Verdana", 12.0F)
        Label11.Location = New Point(640, 212)
        Label11.Name = "Label11"
        Label11.Size = New Size(106, 25)
        Label11.TabIndex = 10
        Label11.Text = "End Time"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Verdana", 12.0F)
        Label12.Location = New Point(640, 275)
        Label12.Name = "Label12"
        Label12.Size = New Size(111, 25)
        Label12.TabIndex = 11
        Label12.Text = "Total Cost"
        ' 
        ' txtInstallationID
        ' 
        txtInstallationID.Enabled = False
        txtInstallationID.Font = New Font("Verdana", 12.0F)
        txtInstallationID.Location = New Point(280, 146)
        txtInstallationID.Margin = New Padding(3, 4, 3, 4)
        txtInstallationID.Name = "txtInstallationID"
        txtInstallationID.ReadOnly = True
        txtInstallationID.Size = New Size(300, 32)
        txtInstallationID.TabIndex = 12
        txtInstallationID.Text = "Auto-Generated"
        ' 
        ' cboClient
        ' 
        cboClient.Font = New Font("Verdana", 12.0F)
        cboClient.FormattingEnabled = True
        cboClient.Location = New Point(280, 209)
        cboClient.Margin = New Padding(3, 4, 3, 4)
        cboClient.Name = "cboClient"
        cboClient.Size = New Size(300, 33)
        cboClient.TabIndex = 13
        ' 
        ' cboTechnician
        ' 
        cboTechnician.Font = New Font("Verdana", 12.0F)
        cboTechnician.FormattingEnabled = True
        cboTechnician.Location = New Point(280, 271)
        cboTechnician.Margin = New Padding(3, 4, 3, 4)
        cboTechnician.Name = "cboTechnician"
        cboTechnician.Size = New Size(300, 33)
        cboTechnician.TabIndex = 14
        ' 
        ' dtpInstallationDate
        ' 
        dtpInstallationDate.Font = New Font("Verdana", 12.0F)
        dtpInstallationDate.Format = DateTimePickerFormat.Short
        dtpInstallationDate.Location = New Point(280, 334)
        dtpInstallationDate.Margin = New Padding(3, 4, 3, 4)
        dtpInstallationDate.Name = "dtpInstallationDate"
        dtpInstallationDate.Size = New Size(300, 32)
        dtpInstallationDate.TabIndex = 15
        ' 
        ' txtLocation
        ' 
        txtLocation.Font = New Font("Verdana", 12.0F)
        txtLocation.Location = New Point(280, 396)
        txtLocation.Margin = New Padding(3, 4, 3, 4)
        txtLocation.Name = "txtLocation"
        txtLocation.Size = New Size(300, 32)
        txtLocation.TabIndex = 16
        ' 
        ' cboInstallationType
        ' 
        cboInstallationType.Font = New Font("Verdana", 12.0F)
        cboInstallationType.FormattingEnabled = True
        cboInstallationType.Items.AddRange(New Object() {"CCTV Installation", "Electrical Installation", "Mixed Installation", "Upgrade", "Replacement"})
        cboInstallationType.Location = New Point(280, 459)
        cboInstallationType.Margin = New Padding(3, 4, 3, 4)
        cboInstallationType.Name = "cboInstallationType"
        cboInstallationType.Size = New Size(300, 33)
        cboInstallationType.TabIndex = 17
        ' 
        ' numNumberOfDevices
        ' 
        numNumberOfDevices.Font = New Font("Verdana", 12.0F)
        numNumberOfDevices.Location = New Point(280, 521)
        numNumberOfDevices.Margin = New Padding(3, 4, 3, 4)
        numNumberOfDevices.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        numNumberOfDevices.Name = "numNumberOfDevices"
        numNumberOfDevices.Size = New Size(300, 32)
        numNumberOfDevices.TabIndex = 18
        ' 
        ' cboStatus
        ' 
        cboStatus.Font = New Font("Verdana", 12.0F)
        cboStatus.FormattingEnabled = True
        cboStatus.Items.AddRange(New Object() {"Pending", "In Progress", "Completed", "Cancelled"})
        cboStatus.Location = New Point(280, 584)
        cboStatus.Margin = New Padding(3, 4, 3, 4)
        cboStatus.Name = "cboStatus"
        cboStatus.Size = New Size(300, 33)
        cboStatus.TabIndex = 19
        ' 
        ' dtpStartTime
        ' 
        dtpStartTime.CustomFormat = "MM/dd/yyyy hh:mm tt"
        dtpStartTime.Font = New Font("Verdana", 12.0F)
        dtpStartTime.Format = DateTimePickerFormat.Custom
        dtpStartTime.Location = New Point(800, 146)
        dtpStartTime.Margin = New Padding(3, 4, 3, 4)
        dtpStartTime.Name = "dtpStartTime"
        dtpStartTime.ShowUpDown = True
        dtpStartTime.Size = New Size(300, 32)
        dtpStartTime.TabIndex = 20
        ' 
        ' dtpEndTime
        ' 
        dtpEndTime.CustomFormat = "MM/dd/yyyy hh:mm tt"
        dtpEndTime.Font = New Font("Verdana", 12.0F)
        dtpEndTime.Format = DateTimePickerFormat.Custom
        dtpEndTime.Location = New Point(800, 209)
        dtpEndTime.Margin = New Padding(3, 4, 3, 4)
        dtpEndTime.Name = "dtpEndTime"
        dtpEndTime.ShowUpDown = True
        dtpEndTime.Size = New Size(300, 32)
        dtpEndTime.TabIndex = 21
        ' 
        ' txtTotalCost
        ' 
        txtTotalCost.Font = New Font("Verdana", 12.0F)
        txtTotalCost.Location = New Point(800, 271)
        txtTotalCost.Margin = New Padding(3, 4, 3, 4)
        txtTotalCost.Name = "txtTotalCost"
        txtTotalCost.Size = New Size(300, 32)
        txtTotalCost.TabIndex = 22
        txtTotalCost.Text = "0.00"
        ' 
        ' txtWarrantyPeriod
        ' 
        txtWarrantyPeriod.Font = New Font("Verdana", 12.0F)
        txtWarrantyPeriod.Location = New Point(800, 334)
        txtWarrantyPeriod.Margin = New Padding(3, 4, 3, 4)
        txtWarrantyPeriod.Name = "txtWarrantyPeriod"
        txtWarrantyPeriod.Size = New Size(300, 32)
        txtWarrantyPeriod.TabIndex = 24
        txtWarrantyPeriod.Text = "1 Year"
        ' 
        ' txtAssignedTeam
        ' 
        txtAssignedTeam.Font = New Font("Verdana", 12.0F)
        txtAssignedTeam.Location = New Point(800, 396)
        txtAssignedTeam.Margin = New Padding(3, 4, 3, 4)
        txtAssignedTeam.Name = "txtAssignedTeam"
        txtAssignedTeam.Size = New Size(300, 32)
        txtAssignedTeam.TabIndex = 26
        ' 
        ' txtRemarks
        ' 
        txtRemarks.Font = New Font("Verdana", 12.0F)
        txtRemarks.Location = New Point(45, 675)
        txtRemarks.Margin = New Padding(3, 4, 3, 4)
        txtRemarks.Multiline = True
        txtRemarks.Name = "txtRemarks"
        txtRemarks.Size = New Size(1055, 124)
        txtRemarks.TabIndex = 27
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.MidnightBlue
        btnSave.Font = New Font("Verdana", 16.2F, FontStyle.Bold)
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(45, 838)
        btnSave.Margin = New Padding(3, 4, 3, 4)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(200, 75)
        btnSave.TabIndex = 28
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.Gray
        btnClear.Font = New Font("Verdana", 16.2F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(280, 838)
        btnClear.Margin = New Padding(3, 4, 3, 4)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(200, 75)
        btnClear.TabIndex = 29
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.Crimson
        btnCancel.Font = New Font("Verdana", 16.2F, FontStyle.Bold)
        btnCancel.ForeColor = Color.White
        btnCancel.Location = New Point(900, 838)
        btnCancel.Margin = New Padding(3, 4, 3, 4)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(200, 75)
        btnCancel.TabIndex = 30
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Verdana", 12.0F)
        Label13.Location = New Point(640, 338)
        Label13.Name = "Label13"
        Label13.Size = New Size(176, 25)
        Label13.TabIndex = 23
        Label13.Text = "Warranty Period"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Verdana", 12.0F)
        Label14.Location = New Point(640, 400)
        Label14.Name = "Label14"
        Label14.Size = New Size(161, 25)
        Label14.TabIndex = 25
        Label14.Text = "Assigned Team"
        ' 
        ' Admin_INSTALLATIONS_Add
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1150, 950)
        Controls.Add(btnCancel)
        Controls.Add(btnClear)
        Controls.Add(btnSave)
        Controls.Add(txtRemarks)
        Controls.Add(txtAssignedTeam)
        Controls.Add(Label14)
        Controls.Add(txtWarrantyPeriod)
        Controls.Add(Label13)
        Controls.Add(txtTotalCost)
        Controls.Add(dtpEndTime)
        Controls.Add(dtpStartTime)
        Controls.Add(cboStatus)
        Controls.Add(numNumberOfDevices)
        Controls.Add(cboInstallationType)
        Controls.Add(txtLocation)
        Controls.Add(dtpInstallationDate)
        Controls.Add(cboTechnician)
        Controls.Add(cboClient)
        Controls.Add(txtInstallationID)
        Controls.Add(Label12)
        Controls.Add(Label11)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        Name = "Admin_INSTALLATIONS_Add"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Add New Installation"
        CType(numNumberOfDevices, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtInstallationID As TextBox
    Friend WithEvents cboClient As ComboBox
    Friend WithEvents cboTechnician As ComboBox
    Friend WithEvents dtpInstallationDate As DateTimePicker
    Friend WithEvents txtLocation As TextBox
    Friend WithEvents cboInstallationType As ComboBox
    Friend WithEvents numNumberOfDevices As NumericUpDown
    Friend WithEvents cboStatus As ComboBox
    Friend WithEvents dtpStartTime As DateTimePicker
    Friend WithEvents dtpEndTime As DateTimePicker
    Friend WithEvents txtTotalCost As TextBox
    Friend WithEvents txtWarrantyPeriod As TextBox
    Friend WithEvents txtAssignedTeam As TextBox
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
End Class