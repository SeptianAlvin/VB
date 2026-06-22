<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AdminForm
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.dgvAdmin = New System.Windows.Forms.DataGridView()
        Me.gbInput = New System.Windows.Forms.GroupBox()
        Me.cmb_ruang = New System.Windows.Forms.ComboBox()
        Me.cmb_waktu = New System.Windows.Forms.ComboBox()
        Me.cmb_dosen = New System.Windows.Forms.ComboBox()
        Me.cmb_matakuliah = New System.Windows.Forms.ComboBox()
        Me.cmb_hari = New System.Windows.Forms.ComboBox()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.LabelHari = New System.Windows.Forms.Label()
        CType(Me.dgvAdmin, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbInput.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(1476, 77)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "PANEL KELOLA JADWAL KULIAH"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'dgvAdmin
        '
        Me.dgvAdmin.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvAdmin.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAdmin.Location = New System.Drawing.Point(510, 100)
        Me.dgvAdmin.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.dgvAdmin.Name = "dgvAdmin"
        Me.dgvAdmin.RowHeadersWidth = 62
        Me.dgvAdmin.Size = New System.Drawing.Size(945, 738)
        Me.dgvAdmin.TabIndex = 1
        '
        'gbInput
        '
        Me.gbInput.Controls.Add(Me.cmb_hari)
        Me.gbInput.Controls.Add(Me.LabelHari)
        Me.gbInput.Controls.Add(Me.cmb_ruang)
        Me.gbInput.Controls.Add(Me.cmb_waktu)
        Me.gbInput.Controls.Add(Me.cmb_dosen)
        Me.gbInput.Controls.Add(Me.cmb_matakuliah)
        Me.gbInput.Controls.Add(Me.btnTambah)
        Me.gbInput.Controls.Add(Me.btnHapus)
        Me.gbInput.Controls.Add(Me.btnSimpan)
        Me.gbInput.Controls.Add(Me.cmbStatus)
        Me.gbInput.Controls.Add(Me.Label5)
        Me.gbInput.Controls.Add(Me.Label4)
        Me.gbInput.Controls.Add(Me.Label3)
        Me.gbInput.Controls.Add(Me.Label2)
        Me.gbInput.Controls.Add(Me.Label1)
        Me.gbInput.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gbInput.Location = New System.Drawing.Point(18, 100)
        Me.gbInput.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.gbInput.Name = "gbInput"
        Me.gbInput.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.gbInput.Size = New System.Drawing.Size(465, 738)
        Me.gbInput.TabIndex = 2
        Me.gbInput.TabStop = False
        Me.gbInput.Text = "Form Input"
        '
        'LabelHari
        '
        Me.LabelHari.AutoSize = True
        Me.LabelHari.Location = New System.Drawing.Point(22, 35)
        Me.LabelHari.Name = "LabelHari"
        Me.LabelHari.Size = New System.Drawing.Size(43, 25)
        Me.LabelHari.TabIndex = 17
        Me.LabelHari.Text = "Hari"
        '
        'cmb_hari
        '
        Me.cmb_hari.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_hari.FormattingEnabled = True
        Me.cmb_hari.Location = New System.Drawing.Point(27, 63)
        Me.cmb_hari.Name = "cmb_hari"
        Me.cmb_hari.Size = New System.Drawing.Size(405, 33)
        Me.cmb_hari.TabIndex = 18
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(22, 105)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Waktu"
        '
        'cmb_waktu
        '
        Me.cmb_waktu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_waktu.FormattingEnabled = True
        Me.cmb_waktu.Location = New System.Drawing.Point(27, 133)
        Me.cmb_waktu.Name = "cmb_waktu"
        Me.cmb_waktu.Size = New System.Drawing.Size(405, 33)
        Me.cmb_waktu.TabIndex = 15
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(22, 175)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(104, 25)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Mata Kuliah"
        '
        'cmb_matakuliah
        '
        Me.cmb_matakuliah.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_matakuliah.FormattingEnabled = True
        Me.cmb_matakuliah.Location = New System.Drawing.Point(27, 203)
        Me.cmb_matakuliah.Name = "cmb_matakuliah"
        Me.cmb_matakuliah.Size = New System.Drawing.Size(405, 33)
        Me.cmb_matakuliah.TabIndex = 13
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(22, 245)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(63, 25)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Dosen"
        '
        'cmb_dosen
        '
        Me.cmb_dosen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_dosen.FormattingEnabled = True
        Me.cmb_dosen.Location = New System.Drawing.Point(27, 273)
        Me.cmb_dosen.Name = "cmb_dosen"
        Me.cmb_dosen.Size = New System.Drawing.Size(405, 33)
        Me.cmb_dosen.TabIndex = 14
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(22, 315)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(63, 25)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Ruang"
        '
        'cmb_ruang
        '
        Me.cmb_ruang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_ruang.FormattingEnabled = True
        Me.cmb_ruang.Location = New System.Drawing.Point(27, 343)
        Me.cmb_ruang.Name = "cmb_ruang"
        Me.cmb_ruang.Size = New System.Drawing.Size(405, 33)
        Me.cmb_ruang.TabIndex = 16
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(22, 385)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(60, 25)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Status"
        '
        'cmbStatus
        '
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Items.AddRange(New Object() {"Terjadwal", "Mulai", "Batal", "Selesai"})
        Me.cmbStatus.Location = New System.Drawing.Point(27, 413)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(403, 33)
        Me.cmbStatus.TabIndex = 9
        '
        'btnTambah
        '
        Me.btnTambah.BackColor = System.Drawing.Color.SeaGreen
        Me.btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambah.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnTambah.ForeColor = System.Drawing.Color.White
        Me.btnTambah.Location = New System.Drawing.Point(27, 480)
        Me.btnTambah.Name = "btnTambah"
        Me.btnTambah.Size = New System.Drawing.Size(405, 54)
        Me.btnTambah.TabIndex = 12
        Me.btnTambah.Text = "TAMBAH JADWAL BARU"
        Me.btnTambah.UseVisualStyleBackColor = False
        '
        'btnSimpan
        '
        Me.btnSimpan.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpan.ForeColor = System.Drawing.Color.White
        Me.btnSimpan.Location = New System.Drawing.Point(27, 550)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(405, 54)
        Me.btnSimpan.TabIndex = 10
        Me.btnSimpan.Text = "UPDATE DATA TERPILIH"
        Me.btnSimpan.UseVisualStyleBackColor = False
        '
        'btnHapus
        '
        Me.btnHapus.BackColor = System.Drawing.Color.Crimson
        Me.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnHapus.ForeColor = System.Drawing.Color.White
        Me.btnHapus.Location = New System.Drawing.Point(27, 620)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(405, 54)
        Me.btnHapus.TabIndex = 11
        Me.btnHapus.Text = "HAPUS DATA"
        Me.btnHapus.UseVisualStyleBackColor = False
        '
        'AdminForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1476, 863)
        Me.Controls.Add(Me.gbInput)
        Me.Controls.Add(Me.dgvAdmin)
        Me.Controls.Add(Me.lblTitle)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "AdminForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Halaman Admin - SIAKAD IKADO"
        CType(Me.dgvAdmin, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbInput.ResumeLayout(False)
        Me.gbInput.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents dgvAdmin As System.Windows.Forms.DataGridView
    Friend WithEvents gbInput As System.Windows.Forms.GroupBox
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
    Friend WithEvents cmbStatus As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents LabelHari As System.Windows.Forms.Label
    Friend WithEvents btnTambah As System.Windows.Forms.Button
    Friend WithEvents cmb_matakuliah As ComboBox
    Friend WithEvents cmb_ruang As ComboBox
    Friend WithEvents cmb_waktu As ComboBox
    Friend WithEvents cmb_dosen As ComboBox
    Friend WithEvents cmb_hari As ComboBox
End Class