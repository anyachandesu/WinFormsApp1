<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Admin_MAINTENANCE_LOGS_ViewDetails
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
        GroupBox1 = New GroupBox()
        lblStatus = New Label()
        Label10 = New Label()
        lblMaintenanceType = New Label()
        Label8 = New Label()
        lblMaintenanceDate = New Label()
        Label6 = New Label()
        lblMaintenanceID = New Label()
        Label2 = New Label()
        GroupBox2 = New GroupBox()
        lblTechnicianPhone = New Label()
        Label14 = New Label()
        lblTechnicianSpecialty = New Label()
        Label12 = New Label()
        lblTechnicianName = New Label()
        Label4 = New Label()
        GroupBox3 = New GroupBox()
        lblDeviceSerialNumber = New Label()
        Label22 = New Label()
        lblDeviceModel = New Label()
        Label20 = New Label()
        lblDeviceBrand = New Label()
        Label18 = New Label()
        lblDeviceType = New Label()
        Label16 = New Label()
        GroupBox4 = New GroupBox()
        lblRemarks = New Label()
        Label35 = New Label()
        lblActionsTaken = New Label()
        Label33 = New Label()
        lblDescription = New Label()
        Label31 = New Label()
        lblCost = New Label()
        Label29 = New Label()
        lblDuration = New Label()
        Label27 = New Label()
        lblNextMaintenanceDate = New Label()
        Label25 = New Label()
        btnEdit = New Button()
        btnClose = New Button()
        btnPrint = New Button()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox4.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Verdana", 28.2F, FontStyle.Bold)
        Label1.Location = New Point(30, 38)
        Label1.Name = "Label1"
        Label1.Size = New Size(667, 57)
        Label1.TabIndex = 0
        Label1.Text = "Maintenance Log Details"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(lblStatus)
        GroupBox1.Controls.Add(Label10)
        GroupBox1.Controls.Add(lblMaintenanceType)
        GroupBox1.Controls.Add(Label8)
        GroupBox1.Controls.Add(lblMaintenanceDate)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(lblMaintenanceID)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Font = New Font("Verdana", 12.0F, FontStyle.Bold)
        GroupBox1.Location = New Point(40, 138)
        GroupBox1.Margin = New Padding(3, 4, 3, 4)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(3, 4, 3, 4)
        GroupBox1.Size = New Size(600, 350)
        GroupBox1.TabIndex = 1
        GroupBox1.TabStop = False
        GroupBox1.Text = "Maintenance Information"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Verdana", 11.0F)
        lblStatus.ForeColor = Color.Green
        lblStatus.Location = New Point(250, 250)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(46, 23)
        lblStatus.TabIndex = 7
        lblStatus.Text = "N/A"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Verdana", 11.0F)
        Label10.Location = New Point(30, 250)
        Label10.Name = "Label10"
        Label10.Size = New Size(79, 23)
        Label10.TabIndex = 6
        Label10.Text = "Status:"
        ' 
        ' lblMaintenanceType
        ' 
        lblMaintenanceType.AutoSize = True
        lblMaintenanceType.Font = New Font("Verdana", 11.0F)
        lblMaintenanceType.Location = New Point(250, 188)
        lblMaintenanceType.Name = "lblMaintenanceType"
        lblMaintenanceType.Size = New Size(46, 23)
        lblMaintenanceType.TabIndex = 5
        lblMaintenanceType.Text = "N/A"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Verdana", 11.0F)
        Label8.Location = New Point(30, 188)
        Label8.Name = "Label8"
        Label8.Size = New Size(189, 23)
        Label8.TabIndex = 4
        Label8.Text = "Maintenance Type:"
        ' 
        ' lblMaintenanceDate
        ' 
        lblMaintenanceDate.AutoSize = True
        lblMaintenanceDate.Font = New Font("Verdana", 11.0F)
        lblMaintenanceDate.Location = New Point(250, 125)
        lblMaintenanceDate.Name = "lblMaintenanceDate"
        lblMaintenanceDate.Size = New Size(46, 23)
        lblMaintenanceDate.TabIndex = 3
        lblMaintenanceDate.Text = "N/A"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Verdana", 11.0F)
        Label6.Location = New Point(30, 125)
        Label6.Name = "Label6"
        Label6.Size = New Size(189, 23)
        Label6.TabIndex = 2
        Label6.Text = "Maintenance Date:"
        ' 
        ' lblMaintenanceID
        ' 
        lblMaintenanceID.AutoSize = True
        lblMaintenanceID.Font = New Font("Verdana", 11.0F)
        lblMaintenanceID.Location = New Point(250, 62)
        lblMaintenanceID.Name = "lblMaintenanceID"
        lblMaintenanceID.Size = New Size(46, 23)
        lblMaintenanceID.TabIndex = 1
        lblMaintenanceID.Text = "N/A"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Verdana", 11.0F)
        Label2.Location = New Point(30, 62)
        Label2.Name = "Label2"
        Label2.Size = New Size(168, 23)
        Label2.TabIndex = 0
        Label2.Text = "Maintenance ID:"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(lblTechnicianPhone)
        GroupBox2.Controls.Add(Label14)
        GroupBox2.Controls.Add(lblTechnicianSpecialty)
        GroupBox2.Controls.Add(Label12)
        GroupBox2.Controls.Add(lblTechnicianName)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Font = New Font("Verdana", 12.0F, FontStyle.Bold)
        GroupBox2.Location = New Point(670, 138)
        GroupBox2.Margin = New Padding(3, 4, 3, 4)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(3, 4, 3, 4)
        GroupBox2.Size = New Size(550, 350)
        GroupBox2.TabIndex = 2
        GroupBox2.TabStop = False
        GroupBox2.Text = "Technician Information"
        ' 
        ' lblTechnicianPhone
        ' 
        lblTechnicianPhone.AutoSize = True
        lblTechnicianPhone.Font = New Font("Verdana", 11.0F)
        lblTechnicianPhone.Location = New Point(200, 188)
        lblTechnicianPhone.Name = "lblTechnicianPhone"
        lblTechnicianPhone.Size = New Size(46, 23)
        lblTechnicianPhone.TabIndex = 5
        lblTechnicianPhone.Text = "N/A"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Verdana", 11.0F)
        Label14.Location = New Point(30, 188)
        Label14.Name = "Label14"
        Label14.Size = New Size(77, 23)
        Label14.TabIndex = 4
        Label14.Text = "Phone:"
        ' 
        ' lblTechnicianSpecialty
        ' 
        lblTechnicianSpecialty.AutoSize = True
        lblTechnicianSpecialty.Font = New Font("Verdana", 11.0F)
        lblTechnicianSpecialty.Location = New Point(200, 125)
        lblTechnicianSpecialty.Name = "lblTechnicianSpecialty"
        lblTechnicianSpecialty.Size = New Size(46, 23)
        lblTechnicianSpecialty.TabIndex = 3
        lblTechnicianSpecialty.Text = "N/A"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Verdana", 11.0F)
        Label12.Location = New Point(30, 125)
        Label12.Name = "Label12"
        Label12.Size = New Size(106, 23)
        Label12.TabIndex = 2
        Label12.Text = "Specialty:"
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
        GroupBox3.Controls.Add(lblDeviceSerialNumber)
        GroupBox3.Controls.Add(Label22)
        GroupBox3.Controls.Add(lblDeviceModel)
        GroupBox3.Controls.Add(Label20)
        GroupBox3.Controls.Add(lblDeviceBrand)
        GroupBox3.Controls.Add(Label18)
        GroupBox3.Controls.Add(lblDeviceType)
        GroupBox3.Controls.Add(Label16)
        GroupBox3.Font = New Font("Verdana", 12.0F, FontStyle.Bold)
        GroupBox3.Location = New Point(40, 512)
        GroupBox3.Margin = New Padding(3, 4, 3, 4)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(3, 4, 3, 4)
        GroupBox3.Size = New Size(600, 312)
        GroupBox3.TabIndex = 3
        GroupBox3.TabStop = False
        GroupBox3.Text = "Device Information"
        ' 
        ' lblDeviceSerialNumber
        ' 
        lblDeviceSerialNumber.AutoSize = True
        lblDeviceSerialNumber.Font = New Font("Verdana", 11.0F)
        lblDeviceSerialNumber.Location = New Point(250, 238)
        lblDeviceSerialNumber.Name = "lblDeviceSerialNumber"
        lblDeviceSerialNumber.Size = New Size(46, 23)
        lblDeviceSerialNumber.TabIndex = 7
        lblDeviceSerialNumber.Text = "N/A"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Verdana", 11.0F)
        Label22.Location = New Point(30, 238)
        Label22.Name = "Label22"
        Label22.Size = New Size(156, 23)
        Label22.TabIndex = 6
        Label22.Text = "Serial Number:"
        ' 
        ' lblDeviceModel
        ' 
        lblDeviceModel.AutoSize = True
        lblDeviceModel.Font = New Font("Verdana", 11.0F)
        lblDeviceModel.Location = New Point(250, 175)
        lblDeviceModel.Name = "lblDeviceModel"
        lblDeviceModel.Size = New Size(46, 23)
        lblDeviceModel.TabIndex = 5
        lblDeviceModel.Text = "N/A"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Verdana", 11.0F)
        Label20.Location = New Point(30, 175)
        Label20.Name = "Label20"
        Label20.Size = New Size(76, 23)
        Label20.TabIndex = 4
        Label20.Text = "Model:"
        ' 
        ' lblDeviceBrand
        ' 
        lblDeviceBrand.AutoSize = True
        lblDeviceBrand.Font = New Font("Verdana", 11.0F)
        lblDeviceBrand.Location = New Point(250, 112)
        lblDeviceBrand.Name = "lblDeviceBrand"
        lblDeviceBrand.Size = New Size(46, 23)
        lblDeviceBrand.TabIndex = 3
        lblDeviceBrand.Text = "N/A"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Verdana", 11.0F)
        Label18.Location = New Point(30, 112)
        Label18.Name = "Label18"
        Label18.Size = New Size(75, 23)
        Label18.TabIndex = 2
        Label18.Text = "Brand:"
        ' 
        ' lblDeviceType
        ' 
        lblDeviceType.AutoSize = True
        lblDeviceType.Font = New Font("Verdana", 11.0F)
        lblDeviceType.Location = New Point(250, 50)
        lblDeviceType.Name = "lblDeviceType"
        lblDeviceType.Size = New Size(46, 23)
        lblDeviceType.TabIndex = 1
        lblDeviceType.Text = "N/A"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Verdana", 11.0F)
        Label16.Location = New Point(30, 50)
        Label16.Name = "Label16"
        Label16.Size = New Size(63, 23)
        Label16.TabIndex = 0
        Label16.Text = "Type:"
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(lblRemarks)
        GroupBox4.Controls.Add(Label35)
        GroupBox4.Controls.Add(lblActionsTaken)
        GroupBox4.Controls.Add(Label33)
        GroupBox4.Controls.Add(lblDescription)
        GroupBox4.Controls.Add(Label31)
        GroupBox4.Controls.Add(lblCost)
        GroupBox4.Controls.Add(Label29)
        GroupBox4.Controls.Add(lblDuration)
        GroupBox4.Controls.Add(Label27)
        GroupBox4.Controls.Add(lblNextMaintenanceDate)
        GroupBox4.Controls.Add(Label25)
        GroupBox4.Font = New Font("Verdana", 12.0F, FontStyle.Bold)
        GroupBox4.Location = New Point(670, 512)
        GroupBox4.Margin = New Padding(3, 4, 3, 4)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(3, 4, 3, 4)
        GroupBox4.Size = New Size(550, 562)
        GroupBox4.TabIndex = 4
        GroupBox4.TabStop = False
        GroupBox4.Text = "Additional Details"
        ' 
        ' lblRemarks
        ' 
        lblRemarks.Font = New Font("Verdana", 10.0F)
        lblRemarks.Location = New Point(30, 425)
        lblRemarks.Name = "lblRemarks"
        lblRemarks.Size = New Size(490, 112)
        lblRemarks.TabIndex = 11
        lblRemarks.Text = "N/A"
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Verdana", 11.0F)
        Label35.Location = New Point(30, 388)
        Label35.Name = "Label35"
        Label35.Size = New Size(101, 23)
        Label35.TabIndex = 10
        Label35.Text = "Remarks:"
        ' 
        ' lblActionsTaken
        ' 
        lblActionsTaken.Font = New Font("Verdana", 10.0F)
        lblActionsTaken.Location = New Point(30, 275)
        lblActionsTaken.Name = "lblActionsTaken"
        lblActionsTaken.Size = New Size(490, 100)
        lblActionsTaken.TabIndex = 9
        lblActionsTaken.Text = "N/A"
        ' 
        ' Label33
        ' 
        Label33.AutoSize = True
        Label33.Font = New Font("Verdana", 11.0F)
        Label33.Location = New Point(30, 238)
        Label33.Name = "Label33"
        Label33.Size = New Size(151, 23)
        Label33.TabIndex = 8
        Label33.Text = "Actions Taken:"
        ' 
        ' lblDescription
        ' 
        lblDescription.Font = New Font("Verdana", 10.0F)
        lblDescription.Location = New Point(30, 162)
        lblDescription.Name = "lblDescription"
        lblDescription.Size = New Size(490, 62)
        lblDescription.TabIndex = 7
        lblDescription.Text = "N/A"
        ' 
        ' Label31
        ' 
        Label31.AutoSize = True
        Label31.Font = New Font("Verdana", 11.0F)
        Label31.Location = New Point(30, 125)
        Label31.Name = "Label31"
        Label31.Size = New Size(128, 23)
        Label31.TabIndex = 6
        Label31.Text = "Description:"
        ' 
        ' lblCost
        ' 
        lblCost.AutoSize = True
        lblCost.Font = New Font("Verdana", 11.0F)
        lblCost.Location = New Point(350, 75)
        lblCost.Name = "lblCost"
        lblCost.Size = New Size(46, 23)
        lblCost.TabIndex = 5
        lblCost.Text = "N/A"
        ' 
        ' Label29
        ' 
        Label29.AutoSize = True
        Label29.Font = New Font("Verdana", 11.0F)
        Label29.Location = New Point(270, 75)
        Label29.Name = "Label29"
        Label29.Size = New Size(61, 23)
        Label29.TabIndex = 4
        Label29.Text = "Cost:"
        ' 
        ' lblDuration
        ' 
        lblDuration.AutoSize = True
        lblDuration.Font = New Font("Verdana", 11.0F)
        lblDuration.Location = New Point(350, 38)
        lblDuration.Name = "lblDuration"
        lblDuration.Size = New Size(46, 23)
        lblDuration.TabIndex = 3
        lblDuration.Text = "N/A"
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Font = New Font("Verdana", 11.0F)
        Label27.Location = New Point(270, 38)
        Label27.Name = "Label27"
        Label27.Size = New Size(102, 23)
        Label27.TabIndex = 2
        Label27.Text = "Duration:"
        ' 
        ' lblNextMaintenanceDate
        ' 
        lblNextMaintenanceDate.AutoSize = True
        lblNextMaintenanceDate.Font = New Font("Verdana", 11.0F)
        lblNextMaintenanceDate.Location = New Point(30, 75)
        lblNextMaintenanceDate.Name = "lblNextMaintenanceDate"
        lblNextMaintenanceDate.Size = New Size(46, 23)
        lblNextMaintenanceDate.TabIndex = 1
        lblNextMaintenanceDate.Text = "N/A"
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Verdana", 11.0F)
        Label25.Location = New Point(30, 38)
        Label25.Name = "Label25"
        Label25.Size = New Size(239, 23)
        Label25.TabIndex = 0
        Label25.Text = "Next Maintenance Date:"
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.MidnightBlue
        btnEdit.Font = New Font("Verdana", 14.0F, FontStyle.Bold)
        btnEdit.ForeColor = Color.White
        btnEdit.Location = New Point(40, 875)
        btnEdit.Margin = New Padding(3, 4, 3, 4)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(200, 75)
        btnEdit.TabIndex = 5
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnClose
        ' 
        btnClose.BackColor = Color.Gray
        btnClose.Font = New Font("Verdana", 14.0F, FontStyle.Bold)
        btnClose.ForeColor = Color.White
        btnClose.Location = New Point(1020, 875)
        btnClose.Margin = New Padding(3, 4, 3, 4)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(200, 75)
        btnClose.TabIndex = 6
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.Green
        btnPrint.Font = New Font("Verdana", 14.0F, FontStyle.Bold)
        btnPrint.ForeColor = Color.White
        btnPrint.Location = New Point(280, 875)
        btnPrint.Margin = New Padding(3, 4, 3, 4)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(200, 75)
        btnPrint.TabIndex = 7
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' Admin_MAINTENANCE_LOGS_ViewDetails
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1280, 1000)
        Controls.Add(btnPrint)
        Controls.Add(btnClose)
        Controls.Add(btnEdit)
        Controls.Add(GroupBox4)
        Controls.Add(GroupBox3)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        Name = "Admin_MAINTENANCE_LOGS_ViewDetails"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Maintenance Log Details"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblMaintenanceID As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents lblMaintenanceType As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblMaintenanceDate As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lblTechnicianPhone As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents lblTechnicianSpecialty As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents lblTechnicianName As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents lblDeviceSerialNumber As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents lblDeviceModel As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents lblDeviceBrand As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents lblDeviceType As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents lblRemarks As Label
    Friend WithEvents Label35 As Label
    Friend WithEvents lblActionsTaken As Label
    Friend WithEvents Label33 As Label
    Friend WithEvents lblDescription As Label
    Friend WithEvents Label31 As Label
    Friend WithEvents lblCost As Label
    Friend WithEvents Label29 As Label
    Friend WithEvents lblDuration As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents lblNextMaintenanceDate As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnPrint As Button
End Class