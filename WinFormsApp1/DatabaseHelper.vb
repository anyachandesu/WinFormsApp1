Imports MySql.Data.MySqlClient

Public Class DatabaseHelper
    ' Connection string - matches your database.php config
    Private Shared connectionString As String = "server=localhost;port=3306;database=cj_solution_db;uid=root;pwd=;"

    ' Get MySQL Connection
    Public Shared Function GetConnection() As MySqlConnection
        Return New MySqlConnection(connectionString)
    End Function

    ' Test connection
    Public Shared Function TestConnection() As Boolean
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Return True
            End Using
        Catch ex As Exception
            MessageBox.Show("Database connection failed: " & ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function
End Class