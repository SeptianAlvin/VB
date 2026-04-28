Public Class MainForm

    ' 1. DEKLARASI WADAH DATA
    Public Shared DT_Jadwal As New DataTable()
    Private WithEvents TimerScroll As New Timer()

    ' 2. KETIKA APLIKASI DIBUKA
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Cursor.Hide() ' Sembunyikan panah mouse

        SetupTabelStyle()

        ' Buat kolom & Data awal jika masih kosong
        If DT_Jadwal.Columns.Count = 0 Then
            DT_Jadwal.Columns.Add("Jam")
            DT_Jadwal.Columns.Add("Matkul")
            DT_Jadwal.Columns.Add("Dosen")
            DT_Jadwal.Columns.Add("Ruang")
            DT_Jadwal.Columns.Add("Status")

            DT_Jadwal.Rows.Add("08:00 - 10:30", "Arsitektur Komputer", "Bpk. Gunawan", "Ruang B", "Selesai")
            DT_Jadwal.Rows.Add("08:00 - 10:30", "Pemrograman Web", "Ibu Melani", "Lab Kom 1", "Selesai")
            DT_Jadwal.Rows.Add("10:30 - 13:00", "Basis Data Lanjut", "Bpk. Satria", "Lab Kom 2", "Mulai")
            DT_Jadwal.Rows.Add("10:30 - 13:00", "Jaringan Komputer", "Ibu Diana", "Ruang A", "Mulai")
            DT_Jadwal.Rows.Add("10:30 - 13:00", "Etika Profesi IT", "Bpk. Lukman", "Ruang C", "Mulai")
            DT_Jadwal.Rows.Add("13:00 - 15:30", "Kecerdasan Buatan", "Bpk. Surya", "Lab Kom 3", "Terjadwal")
            DT_Jadwal.Rows.Add("13:00 - 15:30", "Sistem Operasi", "Ibu Sari", "Ruang B", "Batal")
            DT_Jadwal.Rows.Add("13:00 - 15:30", "Kewirausahaan IT", "Bpk. Septian", "Ruang D", "Terjadwal")
            DT_Jadwal.Rows.Add("15:30 - 18:00", "Rekayasa Perangkat Lunak", "Ibu Amelia", "Ruang A", "Terjadwal")
            DT_Jadwal.Rows.Add("15:30 - 18:00", "Grafika Komputer", "Bpk. Rizky", "Lab Animasi", "Terjadwal")
            DT_Jadwal.Rows.Add("18:00 - 20:30", "Pemrograman Mobile", "Bpk. Anton", "Lab Kom 1", "Terjadwal")
            DT_Jadwal.Rows.Add("18:00 - 20:30", "Cloud Computing", "Ibu Maria", "Lab Kom 4", "Batal")
        End If

        ' Hubungkan data ke tabel
        dgvJadwal.DataSource = DT_Jadwal

        TimerUI.Start()
        TimerScroll.Interval = 2000 ' Scroll tiap 2 detik
        TimerScroll.Start()
    End Sub

    ' 3. DESAIN TABEL
    Private Sub SetupTabelStyle()
        dgvJadwal.DefaultCellStyle.Font = New Font("Segoe UI", 16)
        dgvJadwal.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        dgvJadwal.RowTemplate.Height = 50
        dgvJadwal.RowHeadersVisible = False
        dgvJadwal.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvJadwal.BackgroundColor = Color.White
    End Sub

    ' 4. JAM & TEKS BERJALAN
    Private Sub TimerUI_Tick(sender As Object, e As EventArgs) Handles TimerUI.Tick
        lblJam.Text = DateTime.Now.ToString("dd MMM yyyy - HH:mm:ss")

        lblRunningText.Left -= 5
        If lblRunningText.Right < 0 Then lblRunningText.Left = Me.ClientSize.Width
    End Sub

    ' 5. AUTO SCROLL (LOGIKA "MENTOK TEMBOK" - DIJAMIN TAMPIL SEMUA)
    Private Sub TimerScroll_Tick(sender As Object, e As EventArgs) Handles TimerScroll.Tick
        dgvJadwal.Refresh()

        If dgvJadwal.Rows.Count > 0 Then
            ' Catat posisi paling atas saat ini
            Dim atasLama As Integer = dgvJadwal.FirstDisplayedScrollingRowIndex

            ' Coba paksa turun 1 baris
            If atasLama + 1 < dgvJadwal.Rows.Count Then
                dgvJadwal.FirstDisplayedScrollingRowIndex = atasLama + 1
            End If

            ' Jika setelah dipaksa turun posisinya TIDAK BERUBAH (Berarti mentok bawah)
            If dgvJadwal.FirstDisplayedScrollingRowIndex = atasLama Then
                ' Baru kita kembalikan ke paling atas
                dgvJadwal.FirstDisplayedScrollingRowIndex = 0
            End If

            dgvJadwal.ClearSelection()
        End If
    End Sub

    ' 6. WARNA TABEL & IKON
    Private Sub dgvJadwal_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvJadwal.CellFormatting
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvJadwal.Rows(e.RowIndex)
            Dim statusValue As String = If(row.Cells("Status").Value IsNot Nothing, row.Cells("Status").Value.ToString(), "")

            Select Case statusValue
                Case "Mulai"
                    row.DefaultCellStyle.BackColor = Color.LightGreen
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen

                    If dgvJadwal.Columns(e.ColumnIndex).Name = "Matkul" AndAlso e.Value IsNot Nothing Then
                        If Not e.Value.ToString().StartsWith("▶") Then e.Value = "▶  " & e.Value.ToString()
                    End If

                Case "Batal"
                    row.DefaultCellStyle.BackColor = Color.LightPink
                    row.DefaultCellStyle.ForeColor = Color.DarkRed
                Case "Terjadwal"
                    row.DefaultCellStyle.BackColor = Color.LightYellow
                    row.DefaultCellStyle.ForeColor = Color.DarkGoldenrod
            End Select
        End If
    End Sub

    ' 7. ANTI SELEKSI BIRU
    Private Sub dgvJadwal_SelectionChanged(sender As Object, e As EventArgs) Handles dgvJadwal.SelectionChanged
        dgvJadwal.ClearSelection()
    End Sub

    ' 8. SHORTCUT ESC & F12
    Private Sub MainForm_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Cursor.Show()
            If MessageBox.Show("Tutup Sistem TV?", "Keluar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                Me.Close()
            Else
                Cursor.Hide()
            End If
        End If

        If e.KeyCode = Keys.F12 Then
            Cursor.Show()
            If LoginForm.ShowDialog() = DialogResult.OK Then
                AdminForm.ShowDialog()
            End If
            Cursor.Hide()
        End If
    End Sub

End Class