<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class usersList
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
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.col_user = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col_type = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col_btContainer_edit = New System.Windows.Forms.DataGridViewLinkColumn()
        Me.col_btContainer_delete = New System.Windows.Forms.DataGridViewLinkColumn()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.OpçõesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AdicionarUsuárioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditarUsuárioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExcluirUsuárioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.SairToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MinhaContaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditarMeusDadosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExcluirMinhaContaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.SairComumToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.col_user, Me.col_type, Me.col_btContainer_edit, Me.col_btContainer_delete})
        Me.DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridView1.Location = New System.Drawing.Point(0, 24)
        Me.DataGridView1.MultiSelect = False
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(800, 426)
        Me.DataGridView1.TabIndex = 1
        '
        'col_user
        '
        Me.col_user.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.col_user.HeaderText = "Usuário"
        Me.col_user.Name = "col_user"
        Me.col_user.ReadOnly = True
        '
        'col_type
        '
        Me.col_type.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.col_type.HeaderText = "Tipo de Conta"
        Me.col_type.Name = "col_type"
        Me.col_type.ReadOnly = True
        '
        'col_btContainer_edit
        '
        Me.col_btContainer_edit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells
        Me.col_btContainer_edit.HeaderText = ""
        Me.col_btContainer_edit.Name = "col_btContainer_edit"
        Me.col_btContainer_edit.ReadOnly = True
        Me.col_btContainer_edit.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.col_btContainer_edit.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.col_btContainer_edit.Width = 19
        '
        'col_btContainer_delete
        '
        Me.col_btContainer_delete.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells
        Me.col_btContainer_delete.HeaderText = ""
        Me.col_btContainer_delete.Name = "col_btContainer_delete"
        Me.col_btContainer_delete.ReadOnly = True
        Me.col_btContainer_delete.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.col_btContainer_delete.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.col_btContainer_delete.Width = 19
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.OpçõesToolStripMenuItem, Me.MinhaContaToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(800, 24)
        Me.MenuStrip1.TabIndex = 2
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'OpçõesToolStripMenuItem
        '
        Me.OpçõesToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AdicionarUsuárioToolStripMenuItem, Me.EditarUsuárioToolStripMenuItem, Me.ExcluirUsuárioToolStripMenuItem, Me.ToolStripSeparator1, Me.SairToolStripMenuItem})
        Me.OpçõesToolStripMenuItem.Name = "OpçõesToolStripMenuItem"
        Me.OpçõesToolStripMenuItem.Size = New System.Drawing.Size(59, 20)
        Me.OpçõesToolStripMenuItem.Text = "Opções"
        '
        'AdicionarUsuárioToolStripMenuItem
        '
        Me.AdicionarUsuárioToolStripMenuItem.Name = "AdicionarUsuárioToolStripMenuItem"
        Me.AdicionarUsuárioToolStripMenuItem.Size = New System.Drawing.Size(219, 22)
        Me.AdicionarUsuárioToolStripMenuItem.Text = "Adicionar Usuário"
        '
        'EditarUsuárioToolStripMenuItem
        '
        Me.EditarUsuárioToolStripMenuItem.Name = "EditarUsuárioToolStripMenuItem"
        Me.EditarUsuárioToolStripMenuItem.Size = New System.Drawing.Size(219, 22)
        Me.EditarUsuárioToolStripMenuItem.Text = "Editar Usuário Selecionado"
        '
        'ExcluirUsuárioToolStripMenuItem
        '
        Me.ExcluirUsuárioToolStripMenuItem.Name = "ExcluirUsuárioToolStripMenuItem"
        Me.ExcluirUsuárioToolStripMenuItem.Size = New System.Drawing.Size(219, 22)
        Me.ExcluirUsuárioToolStripMenuItem.Text = "Excluir Usuário Selecionado"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(216, 6)
        '
        'SairToolStripMenuItem
        '
        Me.SairToolStripMenuItem.Name = "SairToolStripMenuItem"
        Me.SairToolStripMenuItem.Size = New System.Drawing.Size(219, 22)
        Me.SairToolStripMenuItem.Text = "Sair"
        '
        'MinhaContaToolStripMenuItem
        '
        Me.MinhaContaToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.EditarMeusDadosToolStripMenuItem, Me.ExcluirMinhaContaToolStripMenuItem, Me.ToolStripSeparator2, Me.SairComumToolStripMenuItem})
        Me.MinhaContaToolStripMenuItem.Name = "MinhaContaToolStripMenuItem"
        Me.MinhaContaToolStripMenuItem.Size = New System.Drawing.Size(88, 20)
        Me.MinhaContaToolStripMenuItem.Text = "Minha Conta"
        '
        'EditarMeusDadosToolStripMenuItem
        '
        Me.EditarMeusDadosToolStripMenuItem.Name = "EditarMeusDadosToolStripMenuItem"
        Me.EditarMeusDadosToolStripMenuItem.Size = New System.Drawing.Size(181, 22)
        Me.EditarMeusDadosToolStripMenuItem.Text = "Editar Meus Dados"
        '
        'ExcluirMinhaContaToolStripMenuItem
        '
        Me.ExcluirMinhaContaToolStripMenuItem.Name = "ExcluirMinhaContaToolStripMenuItem"
        Me.ExcluirMinhaContaToolStripMenuItem.Size = New System.Drawing.Size(181, 22)
        Me.ExcluirMinhaContaToolStripMenuItem.Text = "Excluir Minha Conta"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(178, 6)
        '
        'SairComumToolStripMenuItem
        '
        Me.SairComumToolStripMenuItem.Name = "SairComumToolStripMenuItem"
        Me.SairComumToolStripMenuItem.Size = New System.Drawing.Size(181, 22)
        Me.SairComumToolStripMenuItem.Text = "Sair"
        '
        'usersList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "usersList"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lista de Usuários"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents OpçõesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AdicionarUsuárioToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditarUsuárioToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExcluirUsuárioToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents SairToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents col_user As DataGridViewTextBoxColumn
    Friend WithEvents col_type As DataGridViewTextBoxColumn
    Friend WithEvents col_btContainer_edit As DataGridViewLinkColumn
    Friend WithEvents col_btContainer_delete As DataGridViewLinkColumn
    Friend WithEvents MinhaContaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditarMeusDadosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExcluirMinhaContaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents SairComumToolStripMenuItem As ToolStripMenuItem
End Class