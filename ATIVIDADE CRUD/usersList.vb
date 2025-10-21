Public Class usersList
    Private _loggedInUsername As String
    Private _loggedInUserType As Integer

    Public Sub New(loggedInUsername As String, loggedInUserType As Integer)
        InitializeComponent()
        _loggedInUsername = loggedInUsername
        _loggedInUserType = loggedInUserType
    End Sub

    Private Sub usersList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = $"Lista de Usuários (Logado como: {_loggedInUsername})"
        ConfigureUI()
        LoadUsers()
    End Sub

    Private Sub ConfigureUI()
        If _loggedInUserType = 1 Then
            OpçõesToolStripMenuItem.Visible = True
            MinhaContaToolStripMenuItem.Visible = False
            DataGridView1.Columns("col_btContainer_edit").Visible = True
            DataGridView1.Columns("col_btContainer_delete").Visible = True
        Else
            OpçõesToolStripMenuItem.Visible = False
            MinhaContaToolStripMenuItem.Visible = True
            DataGridView1.Columns("col_btContainer_edit").Visible = False
            DataGridView1.Columns("col_btContainer_delete").Visible = False
        End If
    End Sub

    Private Sub LoadUsers()
        DataGridView1.Rows.Clear()
        Dim usersTable As DataTable = helperModule.GetAllUsers()

        For Each row As DataRow In usersTable.Rows
            Dim rowUsername = row("Username").ToString()
            Dim userTypeName = If(CInt(row("UserType")) = 1, "Administrador", "Usuário Comum")
            Dim editLinkText = ""
            Dim deleteLinkText = ""

            If _loggedInUserType = 1 Then
                editLinkText = "Editar"
                If rowUsername.ToLower() = "admin" AndAlso _loggedInUsername.ToLower() <> "admin" Then
                    editLinkText = ""
                End If

                If rowUsername.ToLower() <> "admin" Then
                    deleteLinkText = "Excluir"
                End If
            End If

            DataGridView1.Rows.Add(rowUsername, userTypeName, editLinkText, deleteLinkText)
        Next
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex < 0 Then Return
        If DataGridView1.Rows(e.RowIndex).Cells(e.ColumnIndex).Value Is Nothing OrElse String.IsNullOrEmpty(DataGridView1.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString()) Then
            Return
        End If

        If e.ColumnIndex = DataGridView1.Columns("col_btContainer_edit").Index Then
            PerformEditAction(e.RowIndex)
        End If

        If e.ColumnIndex = DataGridView1.Columns("col_btContainer_delete").Index Then
            PerformDeleteAction(e.RowIndex)
        End If
    End Sub

    Private Sub PerformEditAction(rowIndex As Integer)
        Dim username As String = DataGridView1.Rows(rowIndex).Cells("col_user").Value.ToString()
        Dim userTypeStr As String = DataGridView1.Rows(rowIndex).Cells("col_type").Value.ToString()
        Dim userTypeToEdit As Integer = If(userTypeStr = "Administrador", 1, 0)

        Using editor As New dataEditor(False, username, userTypeToEdit, _loggedInUserType, _loggedInUsername)
            Dim dialogResult = editor.ShowDialog()

            If editor.UserWasDeleted AndAlso username.ToLower() = _loggedInUsername.ToLower() Then
                Me.Close()
                Return
            End If

            If dialogResult = DialogResult.OK AndAlso Not editor.UserWasDeleted Then
                If username.ToLower() = _loggedInUsername.ToLower() Then
                    _loggedInUsername = editor.NewUsername
                    Me.Text = $"Lista de Usuários (Logado como: {_loggedInUsername})"
                End If
                LoadUsers()
            End If
        End Using
    End Sub

    Private Sub PerformDeleteAction(rowIndex As Integer)
        Dim username As String = DataGridView1.Rows(rowIndex).Cells("col_user").Value.ToString()

        If helperModule.DeleteUser(username) Then
            If username.ToLower() = _loggedInUsername.ToLower() Then
                Me.Close()
            Else
                LoadUsers()
            End If
        End If
    End Sub

    Private Sub AdicionarUsuárioToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AdicionarUsuárioToolStripMenuItem.Click
        Dim editor As New dataEditor(True, "", 0, _loggedInUserType, _loggedInUsername)
        If editor.ShowDialog() = DialogResult.OK Then
            LoadUsers()
        End If
    End Sub

    Private Sub EditarUsuárioToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditarUsuárioToolStripMenuItem.Click
        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("Por favor, selecione um usuário para editar.", "Nenhum Usuário Selecionado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        PerformEditAction(DataGridView1.CurrentRow.Index)
    End Sub

    Private Sub ExcluirUsuárioToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExcluirUsuárioToolStripMenuItem.Click
        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("Por favor, selecione um usuário para excluir.", "Nenhum Usuário Selecionado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        PerformDeleteAction(DataGridView1.CurrentRow.Index)
    End Sub

    Private Sub SairToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SairToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Function FindCurrentUserRowIndex() As Integer
        For i As Integer = 0 To DataGridView1.Rows.Count - 1
            If DataGridView1.Rows(i).Cells("col_user").Value.ToString().ToLower() = _loggedInUsername.ToLower() Then
                Return i
            End If
        Next
        Return -1
    End Function

    Private Sub EditarMeusDadosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditarMeusDadosToolStripMenuItem.Click
        Dim rowIndex = FindCurrentUserRowIndex()
        If rowIndex <> -1 Then
            PerformEditAction(rowIndex)
        Else
            MessageBox.Show("Não foi possível encontrar os dados do usuário atual.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub ExcluirMinhaContaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExcluirMinhaContaToolStripMenuItem.Click
        Dim rowIndex = FindCurrentUserRowIndex()
        If rowIndex <> -1 Then
            PerformDeleteAction(rowIndex)
        Else
            MessageBox.Show("Não foi possível encontrar os dados do usuário atual.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub SairComumToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SairComumToolStripMenuItem.Click
        Me.Close()
    End Sub
End Class