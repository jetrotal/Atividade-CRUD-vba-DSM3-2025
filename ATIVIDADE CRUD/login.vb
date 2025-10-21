Public Class login
    Private Sub login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        helperModule.InitializeDatabase()
    End Sub

    Private Sub bt_create_Click(sender As Object, e As EventArgs) Handles bt_create.Click
        ' Passa um nome de usuário logado vazio, já que ninguém está logado nesta tela
        Dim dataEditor As New dataEditor(isNewUser:=True, originalUsername:="", userTypeToEdit:=0, loggedInUserType:=0, loggedInUsername:="")
        dataEditor.ShowDialog()
        txt_pass.Clear()
        txt_user.Clear()
        txt_user.Focus()
    End Sub

    Private Sub bt_logon_Click(sender As Object, e As EventArgs) Handles bt_logon.Click
        If String.IsNullOrWhiteSpace(txt_user.Text) OrElse String.IsNullOrWhiteSpace(txt_pass.Text) Then
            MessageBox.Show("Por favor, preencha o usuário e a senha.", "Campos Vazios", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        helperModule.LogonByType(txt_user.Text, txt_pass.Text)
        txt_pass.Clear()
        txt_user.Clear()
        txt_user.Focus()
    End Sub

End Class