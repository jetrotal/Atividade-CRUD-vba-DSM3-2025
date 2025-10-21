Public Class dataEditor
    Private _isNewUser As Boolean
    Private _originalUsername As String
    Private _loggedInUserType As Integer
    Private _loggedInUsername As String

    Public UserWasDeleted As Boolean = False

    Public ReadOnly Property NewUsername As String
        Get
            Return txt_editUser.Text
        End Get
    End Property

    Public Sub New(isNewUser As Boolean, originalUsername As String, userTypeToEdit As Integer, loggedInUserType As Integer, loggedInUsername As String)
        InitializeComponent()
        _isNewUser = isNewUser
        _originalUsername = originalUsername
        _loggedInUserType = loggedInUserType
        _loggedInUsername = loggedInUsername

        If _isNewUser Then
            Me.Text = "Criar Novo Usuário"
            bt_editRemoveUser.Visible = False
            cb_editUserType.SelectedIndex = 0
            If _loggedInUserType <> 1 Then
                cb_editUserType.Enabled = False
            End If
        Else
            Me.Text = "Editar Dados de Usuário"
            txt_editUser.Text = originalUsername
            cb_editUserType.SelectedIndex = userTypeToEdit
            bt_editRemoveUser.Visible = True
            Label2.Text = "Nova Senha (deixe em branco para não alterar)"

            If _loggedInUserType <> 1 OrElse _originalUsername.ToLower() = "admin" Then
                cb_editUserType.Enabled = False
            End If

            If _originalUsername.ToLower() = "admin" Then
                txt_editUser.Enabled = False
            End If

            If _originalUsername.ToLower() = "admin" AndAlso _loggedInUsername.ToLower() <> "admin" Then
                txt_Editpass.Enabled = False
                bt_editSave.Enabled = False
                bt_editRemoveUser.Enabled = False
                txt_editUser.Enabled = False
                cb_editUserType.Enabled = False
            End If
        End If
    End Sub

    Private Sub bt_editCancel_Click(sender As Object, e As EventArgs) Handles bt_editCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub bt_editSave_Click(sender As Object, e As EventArgs) Handles bt_editSave.Click
        If _isNewUser Then
            helperModule.CreateUser(txt_editUser.Text, txt_Editpass.Text, cb_editUserType.SelectedIndex)
        Else
            helperModule.EditUser(_originalUsername, txt_editUser.Text, txt_Editpass.Text, cb_editUserType.SelectedIndex)
        End If
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub bt_editRemoveUser_Click(sender As Object, e As EventArgs) Handles bt_editRemoveUser.Click
        If helperModule.DeleteUser(txt_editUser.Text) Then
            Me.UserWasDeleted = True
            Me.DialogResult = DialogResult.OK
            Me.Close()
        End If
    End Sub
End Class