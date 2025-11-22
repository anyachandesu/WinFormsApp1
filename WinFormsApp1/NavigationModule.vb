Imports System.Windows.Forms
Imports MySql.Data.MySqlClient
Module NavigationModule
    ' Store the current user information
    Public CurrentUserID As Integer
    Public CurrentUserName As String
    Public CurrentUserRole As String ' "Admin", "Technician", "Client"

    ' Store the main form reference
    Private mainFormReference As Form

    ''' <summary>
    ''' Navigate to a specific form based on form name
    ''' </summary>
    Public Sub NavigateToForm(currentForm As Form, targetFormName As String)
        Try
            Dim targetForm As Form = Nothing

            ' Create instance of target form based on name
            Select Case targetFormName.ToUpper()
                Case "DASHBOARD"
                    targetForm = New AdminDashboard()

                Case "CLIENTS"
                    targetForm = New Admin_CLIENTS()

                Case "TECHNICIANS"
                    targetForm = New Admin_TECHNICIANS()

                Case "SURVEILLANCECAMERA"
                    targetForm = New Admin_SURVEILLANCECAMERA()

                Case "ELECTRICALDEVICES"
                    targetForm = New Admin_ELECTRICALDEVICES()

                Case "INSTALLATIONS"
                    targetForm = New Admin_INSTALLATIONS()

                Case "MAINTENANCELOGS"
                    targetForm = New Admin_MAINTENENANCELOGS()

                Case "SERVICEREQUESTS"
                    targetForm = New Admin_SERVICEREQUESTS()

                Case "REPORTS"
                    targetForm = New Admin_REPORTS()

                Case "SETTINGS"
                    targetForm = New Admin_SETTINGS()

                Case "LOGIN"
                    targetForm = New LOGIN()

                Case "MAIN"
                    targetForm = New MAIN()

                Case Else
                    MessageBox.Show("Form not found: " & targetFormName, "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
            End Select

            ' Show the new form
            If targetForm IsNot Nothing Then
                targetForm.Show()
                currentForm.Hide() ' Hide instead of close to preserve state
            End If

        Catch ex As Exception
            MessageBox.Show("Error navigating to form: " & ex.Message, "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Setup navigation for all buttons in a panel
    ''' </summary>
    Public Sub SetupNavigation(currentForm As Form, navigationPanel As Panel)
        Try
            ' Find all buttons in the panel
            For Each ctrl As Control In navigationPanel.Controls
                If TypeOf ctrl Is Button Then
                    Dim btn As Button = CType(ctrl, Button)

                    ' Add click event handler based on button name
                    Select Case btn.Name.ToUpper()
                        Case "BTNDASHBOARD", "BUTTON1"
                            AddHandler btn.Click, Sub() NavigateToForm(currentForm, "DASHBOARD")

                        Case "BTNCLIENTS", "BUTTON3"
                            AddHandler btn.Click, Sub() NavigateToForm(currentForm, "CLIENTS")

                        Case "BTNTECHNICIAN", "BUTTON2"
                            AddHandler btn.Click, Sub() NavigateToForm(currentForm, "TECHNICIANS")

                        Case "BTNSURVEILLANCECAMERA", "BUTTON10"
                            AddHandler btn.Click, Sub() NavigateToForm(currentForm, "SURVEILLANCECAMERA")

                        Case "BTNELECTRICALDEVICES", "BUTTON11"
                            AddHandler btn.Click, Sub() NavigateToForm(currentForm, "ELECTRICALDEVICES")

                        Case "BTNINSTALLATIONS", "BUTTON4"
                            AddHandler btn.Click, Sub() NavigateToForm(currentForm, "INSTALLATIONS")

                        Case "BTNMAINTENANCELOGS", "BUTTON5"
                            AddHandler btn.Click, Sub() NavigateToForm(currentForm, "MAINTENANCELOGS")

                        Case "BTNSERVICEREQUESTS", "BUTTON6"
                            AddHandler btn.Click, Sub() NavigateToForm(currentForm, "SERVICEREQUESTS")

                        Case "BTNREPORTS", "BUTTON7"
                            AddHandler btn.Click, Sub() NavigateToForm(currentForm, "REPORTS")

                        Case "BTNSETTINGS", "BUTTON8"
                            AddHandler btn.Click, Sub() NavigateToForm(currentForm, "SETTINGS")

                        Case "BTNLOGOUT", "BUTTON9"
                            AddHandler btn.Click, Sub() Logout(currentForm)
                    End Select
                End If
            Next

        Catch ex As Exception
            MessageBox.Show("Error setting up navigation: " & ex.Message, "Setup Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Handle logout functionality
    ''' </summary>
    Public Sub Logout(currentForm As Form)
        Try
            Dim result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                ' Clear user session
                CurrentUserID = 0
                CurrentUserName = ""
                CurrentUserRole = ""

                ' Log the logout activity
                LogActivity("LOGOUT", "User logged out", CurrentUserID)

                ' Navigate to login
                Dim loginForm As New LOGIN()
                loginForm.Show()
                currentForm.Close()
            End If

        Catch ex As Exception
            MessageBox.Show("Error during logout: " & ex.Message, "Logout Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Log user activities for audit trail
    ''' </summary>
    Public Sub LogActivity(activityType As String, description As String, Optional userID As Integer = 0)
        Try
            Using connection As New MySqlConnection(DatabaseConfig.ConnectionString)
                connection.Open()

                Dim query As String = "INSERT INTO AuditLogs (UserID, ActivityType, Description, ActivityDate) VALUES (@UserID, @ActivityType, @Description, NOW())"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@UserID", If(userID = 0, CurrentUserID, userID))
                    command.Parameters.AddWithValue("@ActivityType", activityType)
                    command.Parameters.AddWithValue("@Description", description)

                    command.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            ' Silent fail for logging to prevent disrupting user experience
            Console.WriteLine("Logging Error: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Check if user has permission for specific action
    ''' </summary>
    Public Function HasPermission(requiredRole As String) As Boolean
        Try
            ' Admin has access to everything
            If CurrentUserRole = "Admin" Then
                Return True
            End If

            ' Check specific role permissions
            If CurrentUserRole = requiredRole Then
                Return True
            End If

            Return False

        Catch ex As Exception
            MessageBox.Show("Error checking permissions: " & ex.Message, "Permission Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Display access denied message
    ''' </summary>
    Public Sub ShowAccessDenied()
        MessageBox.Show("You do not have permission to access this feature.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

End Module