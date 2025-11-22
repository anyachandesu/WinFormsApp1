Imports MySql.Data.MySqlClient
Imports System.Net
Imports System.IO
Imports System.Text

Module WebConnection

    ''' <summary>
    ''' Submit service request from website
    ''' </summary>
    Public Function SubmitServiceRequest(
        clientName As String,
        email As String,
        phone As String,
        serviceType As String,
        propertyType As String,
        address As String,
        city As String,
        state As String,
        zipCode As String,
        requirements As String,
        urgency As String
    ) As Boolean

        Try
            Using connection As New MySqlConnection(DatabaseConfig.ConnectionString)
                connection.Open()

                ' Check if client exists by email
                Dim clientID As Integer = GetOrCreateClient(connection, clientName, email, phone, address, city, state, zipCode, propertyType)

                ' Insert service request
                Dim query As String = "INSERT INTO ServiceRequests 
                    (ClientID, RequestDate, RequestType, Description, PriorityLevel, Status, ScheduledDate) 
                    VALUES (@ClientID, NOW(), @RequestType, @Description, @PriorityLevel, 'Pending', NULL)"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@ClientID", clientID)
                    command.Parameters.AddWithValue("@RequestType", serviceType)
                    command.Parameters.AddWithValue("@Description", requirements)
                    command.Parameters.AddWithValue("@PriorityLevel", urgency)

                    command.ExecuteNonQuery()
                End Using

                ' Log activity
                NavigationModule.LogActivity("WEB_SERVICE_REQUEST", $"New service request from website: {clientName}", clientID)

                Return True
            End Using

        Catch ex As Exception
            Console.WriteLine("Error submitting service request: " & ex.Message)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Get or create client from website registration
    ''' </summary>
    Private Function GetOrCreateClient(
        connection As MySqlConnection,
        fullName As String,
        email As String,
        phone As String,
        address As String,
        city As String,
        state As String,
        zipCode As String,
        clientType As String
    ) As Integer

        Try
            ' Split full name into first and last name
            Dim nameParts = fullName.Split(" "c)
            Dim firstName As String = nameParts(0)
            Dim lastName As String = If(nameParts.Length > 1, String.Join(" ", nameParts.Skip(1)), "")

            ' Check if client exists by email
            Dim checkQuery As String = "SELECT ClientID FROM Clients WHERE Email = @Email LIMIT 1"

            Using checkCommand As New MySqlCommand(checkQuery, connection)
                checkCommand.Parameters.AddWithValue("@Email", email)

                Dim result = checkCommand.ExecuteScalar()

                If result IsNot Nothing Then
                    Return Convert.ToInt32(result)
                End If
            End Using

            ' Create new client
            Dim insertQuery As String = "INSERT INTO Clients 
                (FirstName, LastName, ContactNumber, Email, Address, City, Province, PostalCode, ClientType, DateRegistered, Status) 
                VALUES (@FirstName, @LastName, @ContactNumber, @Email, @Address, @City, @Province, @PostalCode, @ClientType, NOW(), 'Active');
                SELECT LAST_INSERT_ID();"

            Using insertCommand As New MySqlCommand(insertQuery, connection)
                insertCommand.Parameters.AddWithValue("@FirstName", firstName)
                insertCommand.Parameters.AddWithValue("@LastName", lastName)
                insertCommand.Parameters.AddWithValue("@ContactNumber", phone)
                insertCommand.Parameters.AddWithValue("@Email", email)
                insertCommand.Parameters.AddWithValue("@Address", address)
                insertCommand.Parameters.AddWithValue("@City", city)
                insertCommand.Parameters.AddWithValue("@Province", state)
                insertCommand.Parameters.AddWithValue("@PostalCode", zipCode)
                insertCommand.Parameters.AddWithValue("@ClientType", clientType)

                Return Convert.ToInt32(insertCommand.ExecuteScalar())
            End Using

        Catch ex As Exception
            Console.WriteLine("Error creating client: " & ex.Message)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Get service request status for client (for website display)
    ''' </summary>
    Public Function GetServiceRequestStatus(email As String) As DataTable
        Dim dt As New DataTable()

        Try
            Using connection As New MySqlConnection(DatabaseConfig.ConnectionString)
                connection.Open()

                Dim query As String = "
                    SELECT 
                        sr.RequestID,
                        sr.RequestDate,
                        sr.RequestType,
                        sr.Status,
                        sr.ScheduledDate,
                        sr.CompletionDate,
                        CONCAT(t.FirstName, ' ', t.LastName) AS TechnicianName,
                        t.ContactNumber AS TechnicianContact
                    FROM ServiceRequests sr
                    INNER JOIN Clients c ON sr.ClientID = c.ClientID
                    LEFT JOIN Technicians t ON sr.TechnicianID = t.TechnicianID
                    WHERE c.Email = @Email
                    ORDER BY sr.RequestDate DESC"

                Using adapter As New MySqlDataAdapter(query, connection)
                    adapter.SelectCommand.Parameters.AddWithValue("@Email", email)
                    adapter.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            Console.WriteLine("Error getting service request status: " & ex.Message)
        End Try

        Return dt
    End Function

    ''' <summary>
    ''' Get available products for website display
    ''' </summary>
    Public Function GetProducts(Optional category As String = "") As DataTable
        Dim dt As New DataTable()

        Try
            Using connection As New MySqlConnection(DatabaseConfig.ConnectionString)
                connection.Open()

                Dim query As String = "
                    SELECT 
                        CameraID AS ProductID,
                        Brand AS ProductName,
                        Model,
                        Type AS Category,
                        'Surveillance Camera' AS ProductType,
                        Status,
                        Resolution AS Specifications
                    FROM SurveillanceCameras
                    WHERE Status = 'Active'
                    
                    UNION ALL
                    
                    SELECT 
                        DeviceID AS ProductID,
                        Brand AS ProductName,
                        Model,
                        Type AS Category,
                        'Electrical Device' AS ProductType,
                        Status,
                        CONCAT('Power: ', PowerRating, ' | Voltage: ', Voltage) AS Specifications
                    FROM ElectricalDevices
                    WHERE Status = 'Active'"

                If Not String.IsNullOrEmpty(category) Then
                    query &= " WHERE Category = @Category"
                End If

                query &= " ORDER BY ProductName"

                Using adapter As New MySqlDataAdapter(query, connection)
                    If Not String.IsNullOrEmpty(category) Then
                        adapter.SelectCommand.Parameters.AddWithValue("@Category", category)
                    End If
                    adapter.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            Console.WriteLine("Error getting products: " & ex.Message)
        End Try

        Return dt
    End Function

    ''' <summary>
    ''' Submit contact form from website
    ''' </summary>
    Public Function SubmitContactForm(name As String, email As String, subject As String, message As String) As Boolean
        Try
            Using connection As New MySqlConnection(DatabaseConfig.ConnectionString)
                connection.Open()

                ' Create a table for contact messages if it doesn't exist
                Dim createTableQuery As String = "
                    CREATE TABLE IF NOT EXISTS ContactMessages (
                        MessageID INT AUTO_INCREMENT PRIMARY KEY,
                        Name VARCHAR(100),
                        Email VARCHAR(100),
                        Subject VARCHAR(200),
                        Message TEXT,
                        SubmittedDate DATETIME,
                        Status VARCHAR(20) DEFAULT 'Unread'
                    )"

                Using createCommand As New MySqlCommand(createTableQuery, connection)
                    createCommand.ExecuteNonQuery()
                End Using

                ' Insert contact message
                Dim insertQuery As String = "INSERT INTO ContactMessages (Name, Email, Subject, Message, SubmittedDate) VALUES (@Name, @Email, @Subject, @Message, NOW())"

                Using command As New MySqlCommand(insertQuery, connection)
                    command.Parameters.AddWithValue("@Name", name)
                    command.Parameters.AddWithValue("@Email", email)
                    command.Parameters.AddWithValue("@Subject", subject)
                    command.Parameters.AddWithValue("@Message", message)

                    command.ExecuteNonQuery()
                End Using

                ' Log activity
                NavigationModule.LogActivity("WEB_CONTACT", $"New contact message from website: {name}", 0)

                Return True
            End Using

        Catch ex As Exception
            Console.WriteLine("Error submitting contact form: " & ex.Message)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Get client information by email (for website login)
    ''' </summary>
    Public Function GetClientByEmail(email As String) As DataRow
        Try
            Using connection As New MySqlConnection(DatabaseConfig.ConnectionString)
                connection.Open()

                Dim query As String = "SELECT * FROM Clients WHERE Email = @Email AND Status = 'Active' LIMIT 1"

                Using adapter As New MySqlDataAdapter(query, connection)
                    adapter.SelectCommand.Parameters.AddWithValue("@Email", email)

                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    If dt.Rows.Count > 0 Then
                        Return dt.Rows(0)
                    End If
                End Using
            End Using

        Catch ex As Exception
            Console.WriteLine("Error getting client: " & ex.Message)
        End Try

        Return Nothing
    End Function

    ''' <summary>
    ''' Create simple web API endpoint handler
    ''' This would be used by your website to communicate with the VB.NET system
    ''' </summary>
    Public Function HandleWebRequest(action As String, parameters As Dictionary(Of String, String)) As String
        Try
            Select Case action.ToUpper()
                Case "SUBMIT_SERVICE_REQUEST"
                    Dim success = SubmitServiceRequest(
                        parameters("clientName"),
                        parameters("email"),
                        parameters("phone"),
                        parameters("serviceType"),
                        parameters("propertyType"),
                        parameters("address"),
                        parameters("city"),
                        parameters("state"),
                        parameters("zipCode"),
                        parameters("requirements"),
                        parameters("urgency")
                    )
                    Return If(success, "SUCCESS", "FAILED")

                Case "GET_REQUEST_STATUS"
                    Dim dt = GetServiceRequestStatus(parameters("email"))
                    Return DataTableToJSON(dt)

                Case "GET_PRODUCTS"
                    Dim category = If(parameters.ContainsKey("category"), parameters("category"), "")
                    Dim dt = GetProducts(category)
                    Return DataTableToJSON(dt)

                Case "SUBMIT_CONTACT"
                    Dim success = SubmitContactForm(
                        parameters("name"),
                        parameters("email"),
                        parameters("subject"),
                        parameters("message")
                    )
                    Return If(success, "SUCCESS", "FAILED")

                Case Else
                    Return "UNKNOWN_ACTION"
            End Select

        Catch ex As Exception
            Console.WriteLine("Error handling web request: " & ex.Message)
            Return "ERROR: " & ex.Message
        End Try
    End Function

    ''' <summary>
    ''' Convert DataTable to JSON string (simple implementation)
    ''' </summary>
    Private Function DataTableToJSON(dt As DataTable) As String
        Try
            Dim json As New StringBuilder()
            json.Append("[")

            For i As Integer = 0 To dt.Rows.Count - 1
                json.Append("{")

                For j As Integer = 0 To dt.Columns.Count - 1
                    json.Append("""" & dt.Columns(j).ColumnName & """:""" & dt.Rows(i)(j).ToString() & """")

                    If j < dt.Columns.Count - 1 Then
                        json.Append(",")
                    End If
                Next

                json.Append("}")

                If i < dt.Rows.Count - 1 Then
                    json.Append(",")
                End If
            Next

            json.Append("]")

            Return json.ToString()

        Catch ex As Exception
            Console.WriteLine("Error converting DataTable to JSON: " & ex.Message)
            Return "[]"
        End Try
    End Function

End Module