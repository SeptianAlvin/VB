Public Class MainForm

    ' 1. DEKLARASI MESIN AUTO SCROLL & SINKRONISASI
    Private WithEvents TimerScroll As New Timer()
    Private WithEvents TimerRefreshDB As New Timer()
    Public Shared DT_Jadwal As New DataTable()

    ' Sub Fungsi Khusus untuk memuat & menyegarkan data langsung dari SQL Server View
    Public Sub LoadDataDariDatabase()
        Try
            ' 1. Tarik semua data jadwal dari SQL Server
            Me.VW_Tampil_Jadwal_TVTableAdapter.Fill(Me.DB_SIAKAD_IKADODataSet1.VW_Tampil_Jadwal_TV)

            ' 2. Deteksi otomatis hari ini dalam Bahasa Indonesia
            Dim hariIni As String = DateTime.Now.ToString("dddd", New Globalization.CultureInfo("id-ID"))

            ' 3. FILTERING & SORTING: Filter hari ini, dan urutkan berdasarkan Jam secara Ascending (terkecil ke terbesar)
            Me.DB_SIAKAD_IKADODataSet1.VW_Tampil_Jadwal_TV.DefaultView.RowFilter = "Hari = '" & hariIni & "'"
            Me.DB_SIAKAD_IKADODataSet1.VW_Tampil_Jadwal_TV.DefaultView.Sort = "Jam ASC"

            ' 4. KECERDASAN OTOMATIS: Ubah status menjadi "Selesai" jika jam saat ini sudah melebihi jam selesai kelas
            Dim waktuSekarang As TimeSpan = DateTime.Now.TimeOfDay

            For Each rowView As DataRowView In Me.DB_SIAKAD_IKADODataSet1.VW_Tampil_Jadwal_TV.DefaultView
                Dim teksJam As String = rowView("Jam").ToString() ' Contoh: "08:00 - 10:30"

                ' Pisahkan teks untuk mengambil jam selesai di sebelah kanan tanda "-"
                If teksJam.Contains("-") Then
                    Dim teksJamSelesai As String = teksJam.Split("-"c)(1).Trim() & ":00" ' Menjadi "10:30:00"
                    Dim jamSelesai As TimeSpan

                    ' Ubah teks menjadi format Waktu dan bandingkan dengan waktu sekarang
                    If TimeSpan.TryParse(teksJamSelesai, jamSelesai) Then
                        If waktuSekarang >= jamSelesai Then
                            rowView("Status") = "Selesai"
                        End If
                    End If
                End If
            Next

            ' 5. Hubungkan DataGridView TV ke data yang sudah disaring, diurutkan, dan diproses statusnya
            dgvJadwal.DataSource = Me.DB_SIAKAD_IKADODataSet1.VW_Tampil_Jadwal_TV

            ' 6. HIDE KOLOM: Sembunyikan kolom pertama (Index 0 = Hari) agar layar lebih lega
            If dgvJadwal.Columns.Count > 0 Then
                dgvJadwal.Columns(0).Visible = False
            End If
        Catch ex As Exception
            ' Mengantisipasi agar aplikasi tidak crash jika koneksi jaringan ke server terputus sementara
        End Try
    End Sub

    ' 2. KETIKA APLIKASI PERTAMA KALI DIBUKA
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Cursor.Hide()

        SetupTabelStyle()
        LoadDataDariDatabase()

        TimerUI.Start()

        ' Timer khusus gulir layar (Tiap 3 detik)
        TimerScroll.Interval = 3000
        TimerScroll.Start()

        ' Timer khusus cek jadwal baru dari Admin ke Database (Tiap 60 detik / 1 menit)
        TimerRefreshDB.Interval = 60000
        TimerRefreshDB.Start()
    End Sub

    ' 3. DESAIN TABEL TV
    Private Sub SetupTabelStyle()
        dgvJadwal.DefaultCellStyle.Font = New Font("Segoe UI", 16)
        dgvJadwal.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        dgvJadwal.RowTemplate.Height = 50
        dgvJadwal.RowHeadersVisible = False
        dgvJadwal.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvJadwal.BackgroundColor = Color.White
    End Sub

    ' 4. LOGIKA JAM & TEKS BERJALAN
    Private Sub TimerUI_Tick(sender As Object, e As EventArgs) Handles TimerUI.Tick
        lblJam.Text = DateTime.Now.ToString("dddd, dd MMM yyyy - HH:mm:ss", New Globalization.CultureInfo("id-ID"))

        lblRunningText.Left -= 5
        If lblRunningText.Right < 0 Then lblRunningText.Left = Me.ClientSize.Width
    End Sub

    ' ===============================================================
    ' A. LOGIKA SCROLL MENTOK TEMBOK (ANTI BLING-BLING)
    ' ===============================================================
    Private Sub TimerScroll_Tick(sender As Object, e As EventArgs) Handles TimerScroll.Tick
        If dgvJadwal.Rows.Count = 0 Then Return

        Dim totalBaris As Integer = dgvJadwal.Rows.Count
        ' Menghitung berapa baris yang sanggup ditampilkan TV secara fisik
        Dim barisTerlihat As Integer = dgvJadwal.DisplayedRowCount(False)

        ' CEGAH KEDIP: Jika semua jadwal sudah muat di 1 layar TV, batalkan animasi scroll!
        If barisTerlihat >= totalBaris Then Return

        ' Logika scroll
        Dim atasLama As Integer = dgvJadwal.FirstDisplayedScrollingRowIndex

        ' Jika posisi atas + jumlah baris di layar sudah mencapai total baris (Tembok Bawah)
        If atasLama + barisTerlihat >= totalBaris Then
            dgvJadwal.FirstDisplayedScrollingRowIndex = 0 ' Kembali ke atas
        Else
            dgvJadwal.FirstDisplayedScrollingRowIndex = atasLama + 1 ' Turun 1 baris
        End If

        dgvJadwal.ClearSelection()
    End Sub

    ' ===============================================================
    ' B. LOGIKA SINKRONISASI DATABASE LATAR BELAKANG (SILENT REFRESH)
    ' ===============================================================
    Private Sub TimerRefreshDB_Tick(sender As Object, e As EventArgs) Handles TimerRefreshDB.Tick
        ' 1. Ingat posisi scroll TV saat ini agar penonton tidak kaget
        Dim posisiScrollSaatIni As Integer = 0
        If dgvJadwal.Rows.Count > 0 Then
            posisiScrollSaatIni = dgvJadwal.FirstDisplayedScrollingRowIndex
        End If

        ' 2. Tarik data terbaru dari SQL Server (Tanpa mengganggu layar)
        LoadDataDariDatabase()

        ' 3. Kembalikan tabel ke posisi scroll semula dengan mulus
        If dgvJadwal.Rows.Count > 0 AndAlso posisiScrollSaatIni < dgvJadwal.Rows.Count Then
            dgvJadwal.FirstDisplayedScrollingRowIndex = posisiScrollSaatIni
        End If

        dgvJadwal.ClearSelection()
    End Sub

    ' 5. LOGIKA PEWARNAAN TABEL
    Private Sub dgvJadwal_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvJadwal.CellFormatting
        ' Cegah error jika tabel belum selesai dimuat
        If e.RowIndex >= 0 AndAlso dgvJadwal.Rows.Count > 0 Then
            Dim row As DataGridViewRow = dgvJadwal.Rows(e.RowIndex)

            ' Gunakan Index ke-5 untuk mengambil nilai dari kolom Status
            Dim statusValue As String = If(row.Cells(5).Value IsNot Nothing, row.Cells(5).Value.ToString(), "")

            Select Case statusValue
                Case "Mulai"
                    row.DefaultCellStyle.BackColor = Color.LightGreen
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen

                    ' Gunakan Index ke-2 untuk menambahkan ikon panah pada kolom Matkul
                    If e.ColumnIndex = 2 AndAlso e.Value IsNot Nothing Then
                        If Not e.Value.ToString().StartsWith("▶") Then e.Value = "▶  " & e.Value.ToString()
                    End If

                Case "Batal"
                    row.DefaultCellStyle.BackColor = Color.LightPink
                    row.DefaultCellStyle.ForeColor = Color.DarkRed
                Case "Terjadwal"
                    row.DefaultCellStyle.BackColor = Color.LightYellow
                    row.DefaultCellStyle.ForeColor = Color.DarkGoldenrod
                Case "Selesai"
                    ' Memberikan warna abu-abu samar untuk kelas yang sudah selesai
                    row.DefaultCellStyle.BackColor = Color.WhiteSmoke
                    row.DefaultCellStyle.ForeColor = Color.DarkGray
            End Select
        End If
    End Sub

    Private Sub dgvJadwal_SelectionChanged(sender As Object, e As EventArgs) Handles dgvJadwal.SelectionChanged
        dgvJadwal.ClearSelection()
    End Sub

    ' 6. SHORTCUT KEYBOARD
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
                LoadDataDariDatabase()
            End If
            Cursor.Hide()
        End If
    End Sub
End Class