<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Admin_MAINTENANCE_LOGS_Add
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
        txtMaintenanceID = New TextBox()
        cboTechnician = New ComboBox()
        cboDeviceType = New ComboBox()
        cboDevice = New ComboBox()
        dtpMaintenanceDate = New DateTimePicker()
        cboMaintenanceType = New ComboBox()
        txtDescription = New TextBox()
        txtActionsTaken = New TextBox()
        dtpNextMaintenanceDate = New DateTimePicker()
        cboStatus = New ComboBox()
        numDuration = New NumericUpDown()
        txtCost = New TextBox()
        txtRemarks = New TextBox()
        btnSave = New Button()
        btnClear = New Button()
        btnCancel = New Button()
        CType(numDuration, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Verdana", 28.2F, FontStyle.Bold)
        Label1.Location = New Point(30, 38)
        Label1.Name = "Label1"
        Label1.Size = New Size(587, 57)
        Label1.TabIndex = 0
        Label1.Text = "Add Maintenance Log"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Verdana", 12.0F)
        Label2.Location = New Point(40, 150)
        Label2.Name = "Label2"
        Label2.Size = New Size(170, 25)
        Label2.TabIndex = 1
        Label2.Text = "Maintenance ID"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Verdana", 12.0F)
        Label3.Location = New Point(40, 212)
        Label3.Name = "Label3"
        Label3.Size = New Size(137, 25)
        Label3.TabIndex = 2
        Label3.Text = "Technician *"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Verdana", 12.0F)
        Label4.Location = New Point(40, 275)
        Label4.Name = "Label4"
        Label4.Size = New Size(152, 25)
        Label4.TabIndex = 3
        Label4.Text = "Device Type *"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Verdana", 12.0F)
        Label5.Location = New Point(40, 338)
        Label5.Name = "Label5"
        Label5.Size = New Size(99, 25)
        Label5.TabIndex = 4
        Label5.Text = "Device *"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Verdana", 12.0F)
        Label6.Location = New Point(40, 400)
        Label6.Name = "Label6"
        Label6.Size = New Size(214, 25)
        Label6.TabIndex = 5
        Label6.Text = "Maintenance Date *"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Verdana", 12.0F)
        Label7.Location = New Point(40, 462)
        Label7.Name = "Label7"
        Label7.Size = New Size(213, 25)
        Label7.TabIndex = 6
        Label7.Text = "Maintenance Type *"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Verdana", 12.0F)
        Label8.Location = New Point(40, 525)
        Label8.Name = "Label8"
        Label8.Size = New Size(97, 25)
        Label8.TabIndex = 7
        Label8.Text = "Status *"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Verdana", 12.0F)
        Label9.Location = New Point(650, 150)
        Label9.Name = "Label9"
        Label9.Size = New Size(182, 25)
        Label9.TabIndex = 8
        Label9.Text = "Duration (hours)"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Verdana", 12.0F)
        Label10.Location = New Point(650, 212)
        Label10.Name = "Label10"
        Label10.Size = New Size(56, 25)
        Label10.TabIndex = 9
        Label10.Text = "Cost"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Verdana", 12.0F)
        Label11.Location = New Point(650, 275)
        Label11.Name = "Label11"
        Label11.Size = New Size(248, 25)
        Label11.TabIndex = 10
        Label11.Text = "Next Maintenance Date"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Verdana", 12.0F)
        Label12.Location = New Point(40, 600)
        Label12.Name = "Label12"
        Label12.Size = New Size(125, 25)
        Label12.TabIndex = 11
        Label12.Text = "Description"
        ' 
        ' txtMaintenanceID
        ' 
        txtMaintenanceID.Enabled = False
        txtMaintenanceID.Font = New Font("Verdana", 12.0F)
        txtMaintenanceID.Location = New Point(280, 146)
        txtMaintenanceID.Margin = New Padding(3, 4, 3, 4)
        txtMaintenanceID.Name = "txtMaintenanceID"
        txtMaintenanceID.ReadOnly = True
        txtMaintenanceID.Size = New Size(300, 32)
        txtMaintenanceID.TabIndex = 12
        txtMaintenanceID.Text = "Auto-Generated"
        ' 
        ' cboTechnician
        ' 
        cboTechnician.Font = New Font("Verdana", 12.0F)
        cboTechnician.FormattingEnabled = True
        cboTechnician.Location = New Point(280, 209)
        cboTechnician.Margin = New Padding(3, 4, 3, 4)
        cboTechnician.Name = "cboTechnician"
        cboTechnician.Size = New Size(300, 33)
        cboTechnician.TabIndex = 13
        ' 
        ' cboDeviceType
        ' 
        cboDeviceType.Font = New Font("Verdana", 12.0F)
        cboDeviceType.FormattingEnabled = True
        cboDeviceType.Items.AddRange(New Object() {"Electrical Device", "Surveillance Camera"})
        cboDeviceType.Location = New Point(280, 271)
        cboDeviceType.Margin = New Padding(3, 4, 3, 4)
        cboDeviceType.Name = "cboDeviceType"
        cboDeviceType.Size = New Size(300, 33)
        cboDeviceType.TabIndex = 14
        ' 
        ' cboDevice
        ' 
        cboDevice.Font = New Font("Verdana", 12.0F)
        cboDevice.FormattingEnabled = True
        cboDevice.Location = New Point(280, 334)
        cboDevice.Margin = New Padding(3, 4, 3, 4)
        cboDevice.Name = "cboDevice"
        cboDevice.Size = New Size(300, 33)
        cboDevice.TabIndex = 15
        ' 
        ' dtpMaintenanceDate
        ' 
        dtpMaintenanceDate.Font = New Font("Verdana", 12.0F)
        dtpMaintenanceDate.Format = DateTimePickerFormat.Short
        dtpMaintenanceDate.Location = New Point(280, 396)
        dtpMaintenanceDate.Margin = New Padding(3, 4, 3, 4)
        dtpMaintenanceDate.Name = "dtpMaintenanceDate"
        dtpMaintenanceDate.Size = New Size(300, 32)
        dtpMaintenanceDate.TabIndex = 16
        ' 
        ' cboMaintenanceType
        ' 
        cboMaintenanceType.Font = New Font("Verdana", 12.0F)
        cboMaintenanceType.FormattingEnabled = True
        cboMaintenanceType.Items.AddRange(New Object() {"Preventive", "Corrective", "Inspection", "Upgrade", "Repair", "Replacement"})
        cboMaintenanceType.Location = New Point(280, 459)
        cboMaintenanceType.Margin = New Padding(3, 4, 3, 4)
        cboMaintenanceType.Name = "cboMaintenanceType"
        cboMaintenanceType.Size = New Size(300, 33)
        cboMaintenanceType.TabIndex = 17
        ' 
        ' txtDescription
        ' 
        txtDescription.Font = New Font("Verdana", 12.0F)
        txtDescription.Location = New Point(45, 650)
        txtDescription.Margin = New Padding(3, 4, 3, 4)
        txtDescription.Multiline = True
        txtDescription.Name = "txtDescription"
        txtDescription.Size = New Size(535, 99)
        txtDescription.TabIndex = 18
        ' 
        ' txtActionsTaken
        ' 
        txtActionsTaken.Font = New Font("Verdana", 12.0F)
        txtActionsTaken.Location = New Point(655, 400)
        txtActionsTaken.Margin = New Padding(3, 4, 3, 4)
        txtActionsTaken.Multiline = True
        txtActionsTaken.Name = "txtActionsTaken"
        txtActionsTaken.Size = New Size(400, 99)
        txtActionsTaken.TabIndex = 19
        ' 
        ' dtpNextMaintenanceDate
        ' 
        dtpNextMaintenanceDate.Font = New Font("Verdana", 12.0F)
        dtpNextMaintenanceDate.Format = DateTimePickerFormat.Short
        dtpNextMaintenanceDate.Location = New Point(920, 271)
        dtpNextMaintenanceDate.Margin = New Padding(3, 4, 3, 4)
        dtpNextMaintenanceDate.Name = "dtpNextMaintenanceDate"
        dtpNextMaintenanceDate.Size = New Size(300, 32)
        dtpNextMaintenanceDate.TabIndex = 20
        ' 
        ' cboStatus
        ' 
        cboStatus.Font = New Font("Verdana", 12.0F)
        cboStatus.FormattingEnabled = True
        cboStatus.Items.AddRange(New Object() {"Pending", "In Progress", "Completed", "Cancelled"})
        cboStatus.Location = New Point(280, 521)
        cboStatus.Margin = New Padding(3, 4, 3, 4)
        cboStatus.Name = "cboStatus"
        cboStatus.Size = New Size(300, 33)
        cboStatus.TabIndex = 21
        ' 
        ' numDuration
        ' 
        numDuration.Font = New Font("Verdana", 12.0F)
        numDuration.Location = New Point(920, 146)
        numDuration.Margin = New Padding(3, 4, 3, 4)
        numDuration.Name = "numDuration"
        numDuration.Size = New Size(300, 32)
        numDuration.TabIndex = 22
        ' 
        ' txtCost
        ' 
        txtCost.Font = New Font("Verdana", 12.0F)
        txtCost.Location = New Point(920, 209)
        txtCost.Margin = New Padding(3, 4, 3, 4)
        txtCost.Name = "txtCost"
        txtCost.Size = New Size(300, 32)
        txtCost.TabIndex = 23
        txtCost.Text = "0.00"
        ' 
        ' txtRemarks
        ' 
        txtRemarks.Font = New Font("Verdana", 12.0F)
        txtRemarks.Location = New Point(655, 650)
        txtRemarks.Margin = New Padding(3, 4, 3, 4)
        txtRemarks.Multiline = True
        txtRemarks.Name = "txtRemarks"
        txtRemarks.Size = New Size(565, 99)
        txtRemarks.TabIndex = 24
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.MidnightBlue
        btnSave.Font = New Font("Verdana", 16.2F, FontStyle.Bold)
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(45, 800)
        btnSave.Margin = New Padding(3, 4, 3, 4)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(200, 75)
        btnSave.TabIndex = 25
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.Gray
        btnClear.Font = New Font("Verdana", 16.2F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(280, 800)
        btnClear.Margin = New Padding(3, 4, 3, 4)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(200, 75)
        btnClear.TabIndex = 26
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.Crimson
        btnCancel.Font = New Font("Verdana", 16.2F, FontStyle.Bold)
        btnCancel.ForeColor = Color.White
        btnCancel.Location = New Point(1020, 800)
        btnCancel.Margin = New Padding(3, 4, 3, 4)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(200, 75)
        btnCancel.TabIndex = 27
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' Admin_MAINTENANCE_LOGS_Add
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1280, 912)
        Controls.Add(btnCancel)
        Controls.Add(btnClear)
        Controls.Add(btnSave)
        Controls.Add(txtRemarks)
        Controls.Add(txtCost)
        Controls.Add(numDuration)
        Controls.Add(cboStatus)
        Controls.Add(dtpNextMaintenanceDate)
        Controls.Add(txtActionsTaken)
        Controls.Add(txtDescription)
        Controls.Add(cboMaintenanceType)
        Controls.Add(dtpMaintenanceDate)
        Controls.Add(cboDevice)
        Controls.Add(cboDeviceType)
        Controls.Add(cboTechnician)
        Controls.Add(txtMaintenanceID)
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
        Name = "Admin_MAINTENANCE_LOGS_Add"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Add Maintenance Log"
        CType(numDuration, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents txtMaintenanceID As TextBox
    Friend WithEvents cboTechnician As ComboBox
    Friend WithEvents cboDeviceType As ComboBox
    Friend WithEvents cboDevice As ComboBox
    Friend WithEvents dtpMaintenanceDate As DateTimePicker
    Friend WithEvents cboMaintenanceType As ComboBox
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents txtActionsTaken As TextBox
    Friend WithEvents dtpNextMaintenanceDate As DateTimePicker
    Friend WithEvents cboStatus As ComboBox
    Friend WithEvents numDuration As NumericUpDown
    Friend WithEvents txtCost As TextBox
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnCancel As Button
End Class