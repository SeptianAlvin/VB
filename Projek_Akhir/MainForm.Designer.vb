<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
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
        Me.components = New System.ComponentModel.Container()
        Me.TableLayoutMain = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblHeader = New System.Windows.Forms.Label()
        Me.lblJam = New System.Windows.Forms.Label()
        Me.dgvJadwal = New System.Windows.Forms.DataGridView()
        Me.pnlFooter = New System.Windows.Forms.Panel()
        Me.lblLegend = New System.Windows.Forms.Label()
        Me.lblRunningText = New System.Windows.Forms.Label()
        Me.TimerUI = New System.Windows.Forms.Timer(Me.components)
        Me.TimerData = New System.Windows.Forms.Timer(Me.components)
        Me.DB_SIAKAD_IKADODataSet1 = New Projek_Akhir.DB_SIAKAD_IKADODataSet1()
        Me.VWTampilJadwalTVBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.VW_Tampil_Jadwal_TVTableAdapter = New Projek_Akhir.DB_SIAKAD_IKADODataSet1TableAdapters.VW_Tampil_Jadwal_TVTableAdapter()
        Me.HariDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JamDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MatkulDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DosenDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RuangDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StatusDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TableLayoutMain.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        CType(Me.dgvJadwal, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlFooter.SuspendLayout()
        CType(Me.DB_SIAKAD_IKADODataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VWTampilJadwalTVBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TableLayoutMain
        '
        Me.TableLayoutMain.ColumnCount = 1
        Me.TableLayoutMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutMain.Controls.Add(Me.pnlHeader, 0, 0)
        Me.TableLayoutMain.Controls.Add(Me.dgvJadwal, 0, 1)
        Me.TableLayoutMain.Controls.Add(Me.pnlFooter, 0, 2)
        Me.TableLayoutMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutMain.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutMain.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TableLayoutMain.Name = "TableLayoutMain"
        Me.TableLayoutMain.RowCount = 3
        Me.TableLayoutMain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 108.0!))
        Me.TableLayoutMain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutMain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 154.0!))
        Me.TableLayoutMain.Size = New System.Drawing.Size(1536, 1106)
        Me.TableLayoutMain.TabIndex = 0
        '
        'pnlHeader
        '
        Me.pnlHeader.Controls.Add(Me.lblHeader)
        Me.pnlHeader.Controls.Add(Me.lblJam)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlHeader.Location = New System.Drawing.Point(4, 5)
        Me.pnlHeader.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1528, 98)
        Me.pnlHeader.TabIndex = 0
        '
        'lblHeader
        '
        Me.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHeader.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeader.Location = New System.Drawing.Point(0, 0)
        Me.lblHeader.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Size = New System.Drawing.Size(1153, 98)
        Me.lblHeader.TabIndex = 0
        Me.lblHeader.Text = "JADWAL PERKULIAHAN IKADO"
        Me.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblJam
        '
        Me.lblJam.Dock = System.Windows.Forms.DockStyle.Right
        Me.lblJam.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblJam.Location = New System.Drawing.Point(1153, 0)
        Me.lblJam.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblJam.Name = "lblJam"
        Me.lblJam.Size = New System.Drawing.Size(375, 98)
        Me.lblJam.TabIndex = 1
        Me.lblJam.Text = "00:00:00"
        Me.lblJam.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'dgvJadwal
        '
        Me.dgvJadwal.AllowUserToAddRows = False
        Me.dgvJadwal.AutoGenerateColumns = False
        Me.dgvJadwal.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvJadwal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvJadwal.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.HariDataGridViewTextBoxColumn, Me.JamDataGridViewTextBoxColumn, Me.MatkulDataGridViewTextBoxColumn, Me.DosenDataGridViewTextBoxColumn, Me.RuangDataGridViewTextBoxColumn, Me.StatusDataGridViewTextBoxColumn})
        Me.dgvJadwal.DataSource = Me.VWTampilJadwalTVBindingSource
        Me.dgvJadwal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvJadwal.Location = New System.Drawing.Point(4, 113)
        Me.dgvJadwal.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.dgvJadwal.Name = "dgvJadwal"
        Me.dgvJadwal.ReadOnly = True
        Me.dgvJadwal.RowHeadersWidth = 62
        Me.dgvJadwal.Size = New System.Drawing.Size(1528, 834)
        Me.dgvJadwal.TabIndex = 1
        '
        'pnlFooter
        '
        Me.pnlFooter.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.pnlFooter.Controls.Add(Me.lblLegend)
        Me.pnlFooter.Controls.Add(Me.lblRunningText)
        Me.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlFooter.Location = New System.Drawing.Point(4, 957)
        Me.pnlFooter.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlFooter.Name = "pnlFooter"
        Me.pnlFooter.Size = New System.Drawing.Size(1528, 144)
        Me.pnlFooter.TabIndex = 2
        '
        'lblLegend
        '
        Me.lblLegend.AutoSize = True
        Me.lblLegend.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblLegend.ForeColor = System.Drawing.Color.Gold
        Me.lblLegend.Location = New System.Drawing.Point(15, 15)
        Me.lblLegend.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblLegend.Name = "lblLegend"
        Me.lblLegend.Size = New System.Drawing.Size(0, 32)
        Me.lblLegend.TabIndex = 1
        '
        'lblRunningText
        '
        Me.lblRunningText.AutoSize = True
        Me.lblRunningText.Font = New System.Drawing.Font("Segoe UI", 20.0!)
        Me.lblRunningText.ForeColor = System.Drawing.Color.White
        Me.lblRunningText.Location = New System.Drawing.Point(15, 69)
        Me.lblRunningText.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblRunningText.Name = "lblRunningText"
        Me.lblRunningText.Size = New System.Drawing.Size(1145, 54)
        Me.lblRunningText.TabIndex = 0
        Me.lblRunningText.Text = "📢 PENGUMUMAN: Pendaftaran KRS Semester Genap Dibuka..."
        '
        'TimerUI
        '
        '
        'TimerData
        '
        Me.TimerData.Interval = 3000
        '
        'DB_SIAKAD_IKADODataSet1
        '
        Me.DB_SIAKAD_IKADODataSet1.DataSetName = "DB_SIAKAD_IKADODataSet1"
        Me.DB_SIAKAD_IKADODataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'VWTampilJadwalTVBindingSource
        '
        Me.VWTampilJadwalTVBindingSource.DataMember = "VW_Tampil_Jadwal_TV"
        Me.VWTampilJadwalTVBindingSource.DataSource = Me.DB_SIAKAD_IKADODataSet1
        '
        'VW_Tampil_Jadwal_TVTableAdapter
        '
        Me.VW_Tampil_Jadwal_TVTableAdapter.ClearBeforeFill = True
        '
        'HariDataGridViewTextBoxColumn
        '
        Me.HariDataGridViewTextBoxColumn.DataPropertyName = "Hari"
        Me.HariDataGridViewTextBoxColumn.HeaderText = "Hari"
        Me.HariDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.HariDataGridViewTextBoxColumn.Name = "HariDataGridViewTextBoxColumn"
        Me.HariDataGridViewTextBoxColumn.ReadOnly = True
        '
        'JamDataGridViewTextBoxColumn
        '
        Me.JamDataGridViewTextBoxColumn.DataPropertyName = "Jam"
        Me.JamDataGridViewTextBoxColumn.HeaderText = "Jam"
        Me.JamDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.JamDataGridViewTextBoxColumn.Name = "JamDataGridViewTextBoxColumn"
        Me.JamDataGridViewTextBoxColumn.ReadOnly = True
        '
        'MatkulDataGridViewTextBoxColumn
        '
        Me.MatkulDataGridViewTextBoxColumn.DataPropertyName = "Matkul"
        Me.MatkulDataGridViewTextBoxColumn.HeaderText = "Matkul"
        Me.MatkulDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.MatkulDataGridViewTextBoxColumn.Name = "MatkulDataGridViewTextBoxColumn"
        Me.MatkulDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DosenDataGridViewTextBoxColumn
        '
        Me.DosenDataGridViewTextBoxColumn.DataPropertyName = "Dosen"
        Me.DosenDataGridViewTextBoxColumn.HeaderText = "Dosen"
        Me.DosenDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.DosenDataGridViewTextBoxColumn.Name = "DosenDataGridViewTextBoxColumn"
        Me.DosenDataGridViewTextBoxColumn.ReadOnly = True
        '
        'RuangDataGridViewTextBoxColumn
        '
        Me.RuangDataGridViewTextBoxColumn.DataPropertyName = "Ruang"
        Me.RuangDataGridViewTextBoxColumn.HeaderText = "Ruang"
        Me.RuangDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.RuangDataGridViewTextBoxColumn.Name = "RuangDataGridViewTextBoxColumn"
        Me.RuangDataGridViewTextBoxColumn.ReadOnly = True
        '
        'StatusDataGridViewTextBoxColumn
        '
        Me.StatusDataGridViewTextBoxColumn.DataPropertyName = "Status"
        Me.StatusDataGridViewTextBoxColumn.HeaderText = "Status"
        Me.StatusDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.StatusDataGridViewTextBoxColumn.Name = "StatusDataGridViewTextBoxColumn"
        Me.StatusDataGridViewTextBoxColumn.ReadOnly = True
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1536, 1106)
        Me.Controls.Add(Me.TableLayoutMain)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "MainForm"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.TableLayoutMain.ResumeLayout(False)
        Me.pnlHeader.ResumeLayout(False)
        CType(Me.dgvJadwal, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlFooter.ResumeLayout(False)
        Me.pnlFooter.PerformLayout()
        CType(Me.DB_SIAKAD_IKADODataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VWTampilJadwalTVBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TableLayoutMain As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblHeader As System.Windows.Forms.Label
    Friend WithEvents lblJam As System.Windows.Forms.Label
    Friend WithEvents dgvJadwal As System.Windows.Forms.DataGridView
    Friend WithEvents pnlFooter As System.Windows.Forms.Panel
    Friend WithEvents lblLegend As System.Windows.Forms.Label
    Friend WithEvents lblRunningText As System.Windows.Forms.Label
    Friend WithEvents TimerUI As System.Windows.Forms.Timer
    Friend WithEvents TimerData As System.Windows.Forms.Timer
    Friend WithEvents DB_SIAKAD_IKADODataSet1 As DB_SIAKAD_IKADODataSet1
    Friend WithEvents VWTampilJadwalTVBindingSource As BindingSource
    Friend WithEvents VW_Tampil_Jadwal_TVTableAdapter As DB_SIAKAD_IKADODataSet1TableAdapters.VW_Tampil_Jadwal_TVTableAdapter
    Friend WithEvents HariDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents JamDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MatkulDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DosenDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RuangDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents StatusDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
End Class