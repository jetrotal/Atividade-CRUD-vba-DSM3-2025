<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class dataEditor
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txt_editUser = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.FlowLayoutPanel2 = New System.Windows.Forms.FlowLayoutPanel()
        Me.cb_editUserType = New System.Windows.Forms.ComboBox()
        Me.bt_editSave = New System.Windows.Forms.Button()
        Me.bt_editCancel = New System.Windows.Forms.Button()
        Me.bt_editRemoveUser = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txt_Editpass = New System.Windows.Forms.TextBox()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.FlowLayoutPanel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.91406!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 88.08594!))
        Me.TableLayoutPanel1.Controls.Add(Me.Label3, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.txt_editUser, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label1, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.FlowLayoutPanel2, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Label2, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.txt_Editpass, 1, 1)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(10, 14)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(543, 85)
        Me.TableLayoutPanel1.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label3.Location = New System.Drawing.Point(3, 56)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(58, 29)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Tipo"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txt_editUser
        '
        Me.txt_editUser.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txt_editUser.Location = New System.Drawing.Point(67, 3)
        Me.txt_editUser.Name = "txt_editUser"
        Me.txt_editUser.Size = New System.Drawing.Size(473, 20)
        Me.txt_editUser.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label1.Location = New System.Drawing.Point(3, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 28)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Usuario"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FlowLayoutPanel2
        '
        Me.FlowLayoutPanel2.Controls.Add(Me.cb_editUserType)
        Me.FlowLayoutPanel2.Controls.Add(Me.bt_editSave)
        Me.FlowLayoutPanel2.Controls.Add(Me.bt_editCancel)
        Me.FlowLayoutPanel2.Controls.Add(Me.bt_editRemoveUser)
        Me.FlowLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlowLayoutPanel2.Location = New System.Drawing.Point(64, 56)
        Me.FlowLayoutPanel2.Margin = New System.Windows.Forms.Padding(0)
        Me.FlowLayoutPanel2.Name = "FlowLayoutPanel2"
        Me.FlowLayoutPanel2.Size = New System.Drawing.Size(479, 29)
        Me.FlowLayoutPanel2.TabIndex = 2
        '
        'cb_editUserType
        '
        Me.cb_editUserType.Cursor = System.Windows.Forms.Cursors.Default
        Me.cb_editUserType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cb_editUserType.FormattingEnabled = True
        Me.cb_editUserType.Items.AddRange(New Object() {"Usuario Comum", "Administrador"})
        Me.cb_editUserType.Location = New System.Drawing.Point(3, 3)
        Me.cb_editUserType.Name = "cb_editUserType"
        Me.cb_editUserType.Size = New System.Drawing.Size(141, 21)
        Me.cb_editUserType.TabIndex = 0
        '
        'bt_editSave
        '
        Me.bt_editSave.Location = New System.Drawing.Point(150, 3)
        Me.bt_editSave.Name = "bt_editSave"
        Me.bt_editSave.Size = New System.Drawing.Size(88, 23)
        Me.bt_editSave.TabIndex = 1
        Me.bt_editSave.Text = "Salvar"
        Me.bt_editSave.UseVisualStyleBackColor = True
        '
        'bt_editCancel
        '
        Me.bt_editCancel.Location = New System.Drawing.Point(244, 3)
        Me.bt_editCancel.Name = "bt_editCancel"
        Me.bt_editCancel.Size = New System.Drawing.Size(88, 23)
        Me.bt_editCancel.TabIndex = 2
        Me.bt_editCancel.Text = "Cancelar"
        Me.bt_editCancel.UseVisualStyleBackColor = True
        '
        'bt_editRemoveUser
        '
        Me.bt_editRemoveUser.BackColor = System.Drawing.Color.RosyBrown
        Me.bt_editRemoveUser.Location = New System.Drawing.Point(338, 3)
        Me.bt_editRemoveUser.Name = "bt_editRemoveUser"
        Me.bt_editRemoveUser.Size = New System.Drawing.Size(127, 23)
        Me.bt_editRemoveUser.TabIndex = 3
        Me.bt_editRemoveUser.Text = "Excluir Usuário"
        Me.bt_editRemoveUser.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label2.Location = New System.Drawing.Point(3, 28)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(58, 28)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Senha"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txt_Editpass
        '
        Me.txt_Editpass.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txt_Editpass.Location = New System.Drawing.Point(67, 31)
        Me.txt_Editpass.Name = "txt_Editpass"
        Me.txt_Editpass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txt_Editpass.Size = New System.Drawing.Size(473, 20)
        Me.txt_Editpass.TabIndex = 1
        '
        'dataEditor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(564, 111)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(580, 150)
        Me.Name = "dataEditor"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Dados de Usuario"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.FlowLayoutPanel2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents txt_editUser As TextBox
    Friend WithEvents FlowLayoutPanel2 As FlowLayoutPanel
    Friend WithEvents bt_editSave As Button
    Friend WithEvents bt_editCancel As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_Editpass As TextBox
    Friend WithEvents bt_editRemoveUser As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents cb_editUserType As ComboBox
End Class