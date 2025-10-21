Imports System.Security.Cryptography
Imports System.Text
Imports System.Data.OleDb

Module helperModule
    Private ReadOnly ConnectionString As String = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=cadastros.mdb"

    Public Sub InitializeDatabase()
        If Not IO.File.Exists("cadastros.mdb") Then
            CreateDatabase()
        End If
    End Sub

    Private Sub CreateDatabase()
        Dim catalog As Object = CreateObject("ADOX.Catalog")
        Try
            catalog.Create(ConnectionString)
            Using conn As New OleDbConnection(ConnectionString)
                conn.Open()
                Dim createTableCmd As New OleDbCommand("CREATE TABLE Users (ID AUTOINCREMENT PRIMARY KEY, Username TEXT(50) UNIQUE, PasswordHash MEMO, Salt MEMO, UserType INT)", conn)
                createTableCmd.ExecuteNonQuery()

                Dim defaultUser As String = "admin"
                Dim defaultPass As String = "admin"
                Dim saltBytes As Byte() = New Byte(31) {}
                Using rng As New RNGCryptoServiceProvider()
                    rng.GetBytes(saltBytes)
                End Using
                Dim salt = Convert.ToBase64String(saltBytes)
                Dim rfc2898DeriveBytes As New Rfc2898DeriveBytes(defaultPass, saltBytes, 10000)
                Dim hash = Convert.ToBase64String(rfc2898DeriveBytes.GetBytes(64))

                Dim insertAdminCmd As New OleDbCommand("INSERT INTO Users (Username, PasswordHash, Salt, UserType) VALUES (@user, @hash, @salt, @type)", conn)
                insertAdminCmd.Parameters.AddWithValue("@user", defaultUser)
                insertAdminCmd.Parameters.AddWithValue("@hash", hash)
                insertAdminCmd.Parameters.AddWithValue("@salt", salt)
                insertAdminCmd.Parameters.AddWithValue("@type", 1)
                insertAdminCmd.ExecuteNonQuery()
            End Using
        Finally
            catalog = Nothing
        End Try
    End Sub

    Public Function VerifyPassword(password As String, storedHash As String, storedSalt As String) As Boolean
        Dim saltBytes = Convert.FromBase64String(storedSalt)
        Dim rfc2898DeriveBytes As New Rfc2898DeriveBytes(password, saltBytes, 10000)
        Return Convert.ToBase64String(rfc2898DeriveBytes.GetBytes(64)) = storedHash
    End Function

    Public Sub LogonByType(user As String, pass As String)
        Using conn As New OleDbConnection(ConnectionString)
            conn.Open()
            Dim cmd As New OleDbCommand("SELECT PasswordHash, Salt, UserType FROM Users WHERE Username = @user", conn)
            cmd.Parameters.AddWithValue("@user", user)

            Dim reader As OleDbDataReader = cmd.ExecuteReader()
            If reader.Read() Then
                Dim storedHash = reader("PasswordHash").ToString()
                Dim storedSalt = reader("Salt").ToString()
                Dim userType = CInt(reader("UserType"))

                If VerifyPassword(pass, storedHash, storedSalt) Then
                    Dim usersListForm As New usersList(user, userType)
                    usersListForm.ShowDialog()
                Else
                    MessageBox.Show("Usuário ou senha inválidos.", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Else
                MessageBox.Show("Usuário ou senha inválidos.", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Using
    End Sub

    Public Sub CreateUser(user As String, pass As String, type As Integer)
        If String.IsNullOrWhiteSpace(user) OrElse String.IsNullOrWhiteSpace(pass) Then
            MessageBox.Show("Usuário e senha não podem estar vazios.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim saltBytes As Byte() = New Byte(31) {}
        Using rng As New RNGCryptoServiceProvider()
            rng.GetBytes(saltBytes)
        End Using
        Dim salt = Convert.ToBase64String(saltBytes)
        Dim rfc2898DeriveBytes As New Rfc2898DeriveBytes(pass, saltBytes, 10000)
        Dim hash = Convert.ToBase64String(rfc2898DeriveBytes.GetBytes(64))

        Try
            Using conn As New OleDbConnection(ConnectionString)
                conn.Open()
                Dim cmd As New OleDbCommand("INSERT INTO Users (Username, PasswordHash, Salt, UserType) VALUES (@user, @hash, @salt, @type)", conn)
                cmd.Parameters.AddWithValue("@user", user)
                cmd.Parameters.AddWithValue("@hash", hash)
                cmd.Parameters.AddWithValue("@salt", salt)
                cmd.Parameters.AddWithValue("@type", type)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Usuário criado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        Catch ex As OleDbException
            If ex.Errors.Count > 0 AndAlso ex.Errors(0).SQLState = "3022" Then
                MessageBox.Show("Este nome de usuário já existe.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show("Ocorreu um erro ao criar o usuário: " & ex.Message, "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Public Sub EditUser(originalUser As String, newUser As String, pass As String, type As Integer)
        Using conn As New OleDbConnection(ConnectionString)
            conn.Open()
            Dim cmd As OleDbCommand

            If Not String.IsNullOrWhiteSpace(pass) Then
                Dim saltBytes As Byte() = New Byte(31) {}
                Using rng As New RNGCryptoServiceProvider()
                    rng.GetBytes(saltBytes)
                End Using
                Dim salt = Convert.ToBase64String(saltBytes)
                Dim rfc2898DeriveBytes As New Rfc2898DeriveBytes(pass, saltBytes, 10000)
                Dim hash = Convert.ToBase64String(rfc2898DeriveBytes.GetBytes(64))

                cmd = New OleDbCommand("UPDATE Users SET Username = @newUser, PasswordHash = @hash, Salt = @salt, UserType = @type WHERE Username = @originalUser", conn)
                cmd.Parameters.AddWithValue("@newUser", newUser)
                cmd.Parameters.AddWithValue("@hash", hash)
                cmd.Parameters.AddWithValue("@salt", salt)
                cmd.Parameters.AddWithValue("@type", type)
                cmd.Parameters.AddWithValue("@originalUser", originalUser)
            Else
                cmd = New OleDbCommand("UPDATE Users SET Username = @newUser, UserType = @type WHERE Username = @originalUser", conn)
                cmd.Parameters.AddWithValue("@newUser", newUser)
                cmd.Parameters.AddWithValue("@type", type)
                cmd.Parameters.AddWithValue("@originalUser", originalUser)
            End If
            cmd.ExecuteNonQuery()
            MessageBox.Show("Usuário atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Using
    End Sub

    Public Function DeleteUser(user As String) As Boolean
        If user.ToLower() = "admin" Then
            MessageBox.Show("O usuário 'admin' padrão não pode ser excluído.", "Ação Proibida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim result As DialogResult
        result = MessageBox.Show("Deseja realmente excluir o usuário " & user & "?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Using conn As New OleDbConnection(ConnectionString)
                conn.Open()
                Dim cmd As New OleDbCommand("DELETE FROM Users WHERE Username = @user", conn)
                cmd.Parameters.AddWithValue("@user", user)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Usuário excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return True
            End Using
        Else
            Return False
        End If
    End Function

    Public Function GetAllUsers() As DataTable
        Dim dt As New DataTable()
        Using conn As New OleDbConnection(ConnectionString)
            conn.Open()
            Dim adapter As New OleDbDataAdapter("SELECT Username, UserType FROM Users", conn)
            adapter.Fill(dt)
        End Using
        Return dt
    End Function
End Module