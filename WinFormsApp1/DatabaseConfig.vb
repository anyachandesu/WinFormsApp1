Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Configuration

Module DatabaseConfig
    ' Database connection string
    Private _connectionString As String = ""
    Private _configFilePath As String = Path.Combine(Application.StartupPath, "config.ini")

    ' Default connection parameters
    Private _server As String = "localhost"
    Private _port As String = "3306"
    Private _database As String = "cj_solution_db"
    Private _username As String = "root"
    Private _password As String = ""

    ''' <summary>
    ''' Get the connection string
    ''' </summary>
    Public ReadOnly Property ConnectionString As String
        Get
            If String.IsNullOrEmpty(_connectionString) Then
                LoadConfiguration()
            End If
            Return _connectionString
        End Get
    End Property

    ''' <summary>
    ''' Get server address
    ''' </summary>
    Public ReadOnly Property Server As String
        Get
            Return _server
        End Get
    End Property

    ''' <summary>
    ''' Get database name
    ''' </summary>
    Public ReadOnly Property Database As String
        Get
            Return _database
        End Get
    End Property

    ''' <summary>
    ''' Load configuration from file
    ''' </summary>
    Public Sub LoadConfiguration()
        Try
            If File.Exists(_configFilePath) Then
                ' Read configuration from file
                Dim lines = File.ReadAllLines(_configFilePath)

                For Each line In lines
                    If line.Contains("=") Then
                        Dim parts = line.Split("="c)
                        Dim key = parts(0).Trim().ToUpper()
                        Dim value = parts(1).Trim()

                        Select Case key
                            Case "SERVER"
                                _server = value
                            Case "PORT"
                                _port = value
                            Case "DATABASE"
                                _database = value
                            Case "USERNAME"
                                _username = value
                            Case "PASSWORD"
                                _password = value
                        End Select
                    End If
                Next
            Else
                ' Create default configuration file
                SaveConfiguration(_server, _port, _database, _username, _password)
            End If

            ' Build connection string
            BuildConnectionString()

        Catch ex As Exception
            MessageBox.Show("Error loading configuration: " & ex.Message, "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Use default connection string
            BuildConnectionString()
        End Try
    End Sub

    ''' <summary>
    ''' Save configuration to file
    ''' </summary>
    Public Sub SaveConfiguration(server As String, port As String, database As String, username As String, password As String)
        Try
            _server = server
            _port = port
            _database = database
            _username = username
            _password = password

            ' Create configuration content
            Dim configContent As New List(Of String) From {
                "# CJ Solution Database Configuration",
                "# Last Updated: " & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                "",
                "SERVER=" & server,
                "PORT=" & port,
                "DATABASE=" & database,
                "USERNAME=" & username,
                "PASSWORD=" & password
            }

            ' Write to file
            File.WriteAllLines(_configFilePath, configContent)

            ' Rebuild connection string
            BuildConnectionString()

            MessageBox.Show("Configuration saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error saving configuration: " & ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Build MySQL connection string
    ''' </summary>
    Private Sub BuildConnectionString()
        _connectionString = $"Server={_server};Port={_port};Database={_database};Uid={_username};Pwd={_password};SslMode=none;Charset=utf8;"
    End Sub

    ''' <summary>
    ''' Test database connection
    ''' </summary>
    Public Function TestConnection() As Boolean
        Try
            Using connection As New MySqlConnection(ConnectionString)
                connection.Open()
                Return True
            End Using

        Catch ex As MySqlException
            MessageBox.Show("Database connection failed: " & ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False

        Catch ex As Exception
            MessageBox.Show("Connection test error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Get connection parameters for display
    ''' </summary>
    Public Function GetConnectionInfo() As Dictionary(Of String, String)
        If String.IsNullOrEmpty(_connectionString) Then
            LoadConfiguration()
        End If

        Return New Dictionary(Of String, String) From {
            {"Server", _server},
            {"Port", _port},
            {"Database", _database},
            {"Username", _username}
        }
    End Function

    ''' <summary>
    ''' Initialize database with required tables
    ''' </summary>
    Public Sub InitializeDatabase()
        Try
            Using connection As New MySqlConnection(ConnectionString)
                connection.Open()

                ' Create AuditLogs table if not exists
                Dim auditLogQuery As String = "
                CREATE TABLE IF NOT EXISTS AuditLogs (
                    LogID INT AUTO_INCREMENT PRIMARY KEY,
                    UserID INT,
                    ActivityType VARCHAR(50),
                    Description TEXT,
                    ActivityDate DATETIME,
                    IPAddress VARCHAR(50),
                    INDEX idx_user (UserID),
                    INDEX idx_date (ActivityDate)
                )"

                Using command As New MySqlCommand(auditLogQuery, connection)
                    command.ExecuteNonQuery()
                End Using

                ' Create Users table if not exists
                Dim usersQuery As String = "
                CREATE TABLE IF NOT EXISTS Users (
                    UserID INT AUTO_INCREMENT PRIMARY KEY,
                    Username VARCHAR(50) UNIQUE NOT NULL,
                    Password VARCHAR(255) NOT NULL,
                    Role VARCHAR(20) NOT NULL,
                    FullName VARCHAR(100),
                    Email VARCHAR(100),
                    Status VARCHAR(20) DEFAULT 'Active',
                    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                    LastLogin DATETIME
                )"

                Using command As New MySqlCommand(usersQuery, connection)
                    command.ExecuteNonQuery()
                End Using

                ' Create default admin user if not exists
                CreateDefaultAdmin(connection)

            End Using

        Catch ex As Exception
            MessageBox.Show("Error initializing database: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Create default admin user
    ''' </summary>
    Private Sub CreateDefaultAdmin(connection As MySqlConnection)
        Try
            ' Check if admin exists
            Dim checkQuery As String = "SELECT COUNT(*) FROM Users WHERE Username = 'admin'"
            Dim count As Integer = 0

            Using command As New MySqlCommand(checkQuery, connection)
                count = Convert.ToInt32(command.ExecuteScalar())
            End Using

            ' If no admin exists, create one
            If count = 0 Then
                Dim insertQuery As String = "INSERT INTO Users (Username, Password, Role, FullName, Email) VALUES (@Username, @Password, @Role, @FullName, @Email)"

                Using command As New MySqlCommand(insertQuery, connection)
                    command.Parameters.AddWithValue("@Username", "admin")
                    command.Parameters.AddWithValue("@Password", HashPassword("admin123")) ' Default password
                    command.Parameters.AddWithValue("@Role", "Admin")
                    command.Parameters.AddWithValue("@FullName", "System Administrator")
                    command.Parameters.AddWithValue("@Email", "admin@cjsolution.com")

                    command.ExecuteNonQuery()
                End Using
            End If

        Catch ex As Exception
            ' Silent fail
            Console.WriteLine("Error creating default admin: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Simple password hashing (use a proper hashing algorithm in production)
    ''' </summary>
    Private Function HashPassword(password As String) As String
        ' This is a simple hash - use BCrypt or similar in production
        Using sha256 As New System.Security.Cryptography.SHA256Managed()
            Dim bytes = System.Text.Encoding.UTF8.GetBytes(password)
            Dim hash = sha256.ComputeHash(bytes)
            Return Convert.ToBase64String(hash)
        End Using
    End Function

End Module