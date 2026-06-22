Imports System.Data.SqlClient

Public Class AdminForm
    ' 1. STRING KONEKSI (Sudah disesuaikan dengan Server aslimu)
    Dim connString As String = "Data Source=alvin\sqlexpress;Initial Catalog=DB_SIAKAD_IKADO;Integrated Security=True;TrustServerCertificate=True"

    ' Variabel global untuk menyimpan ID Jadwal yang sedang diklik
    Dim selectedJadwalID As Integer = 0

    Private Sub AdminForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmb_waktu.Items.Clear()
        cmb_waktu.Items.AddRange(New String() {"08:00 - 10:30", "10:30 - 13:00", "13:00 - 15:30", "15:30 - 18:00", "18:00 - 20:30"})

        cmbStatus.Items.Clear()
        cmbStatus.Items.AddRange(New String() {"Terjadwal", "Mulai", "Batal", "Selesai"})

        LoadDataDropdown()
        LoadDataTabelUtama()
    End Sub

    ' ===============================================================
    ' FUNGSI RESET FORM KETIKA KLIK AREA KOSONG
    ' ===============================================================
    Private Sub BersihkanForm()
        selectedJadwalID = 0
        cmb_hari.SelectedIndex = -1
        cmb_waktu.SelectedIndex = -1
        cmb_matakuliah.SelectedIndex = -1
        cmb_dosen.SelectedIndex = -1
        cmb_ruang.SelectedIndex = -1
        cmbStatus.SelectedIndex = -1
    End Sub

    ' ===============================================================
    ' MENGISI DROPDOWN
    ' ===============================================================
    Sub LoadDataDropdown()
        Try
            Using conn As New SqlConnection(connString)
                conn.Open()
                ' Data Hari
                Dim cmdHari As New SqlCommand("SELECT ID_Hari, Nama_Hari FROM Master_Hari", conn)
                Dim dtHari As New DataTable()
                dtHari.Load(cmdHari.ExecuteReader())
                cmb_hari.DataSource = dtHari
                cmb_hari.DisplayMember = "Nama_Hari"
                cmb_hari.ValueMember = "ID_Hari"

                ' Data Matkul
                Dim cmdMatkul As New SqlCommand("SELECT ID_Matkul, Nama_Matkul FROM Master_Matkul", conn)
                Dim dtMatkul As New DataTable()
                dtMatkul.Load(cmdMatkul.ExecuteReader())
                cmb_matakuliah.DataSource = dtMatkul
                cmb_matakuliah.DisplayMember = "Nama_Matkul"
                cmb_matakuliah.ValueMember = "ID_Matkul"

                ' Data Dosen
                Dim cmdDosen As New SqlCommand("SELECT ID_Dosen, Nama_Dosen FROM Master_Dosen", conn)
                Dim dtDosen As New DataTable()
                dtDosen.Load(cmdDosen.ExecuteReader())
                cmb_dosen.DataSource = dtDosen
                cmb_dosen.DisplayMember = "Nama_Dosen"
                cmb_dosen.ValueMember = "ID_Dosen"

                ' Data Ruang
                Dim cmdRuang As New SqlCommand("SELECT ID_Ruang, Nama_Ruang FROM Master_Ruang", conn)
                Dim dtRuang As New DataTable()
                dtRuang.Load(cmdRuang.ExecuteReader())
                cmb_ruang.DataSource = dtRuang
                cmb_ruang.DisplayMember = "Nama_Ruang"
                cmb_ruang.ValueMember = "ID_Ruang"
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat Data Dropdown! " & ex.Message, "Error Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================================================
    ' MENGISI DATA JADWAL (URUT SENIN-JUMAT & JAM)
    ' ===============================================================
    Sub LoadDataTabelUtama()
        Try
            Using conn As New SqlConnection(connString)
                conn.Open()
                ' Query ini diubah agar mengurutkan berdasarkan ID Angka dari Hari, bukan Huruf Abjad
                Dim queryUrut As String = "SELECT V.* FROM VW_Kelola_Jadwal_Admin V JOIN Master_Hari H ON V.Hari = H.Nama_Hari ORDER BY H.ID_Hari ASC, V.Jam_Mulai ASC"
                Dim cmd As New SqlCommand(queryUrut, conn)
                Dim dt As New DataTable()
                dt.Load(cmd.ExecuteReader())
                dgvAdmin.DataSource = dt
            End Using

            If dgvAdmin.Columns.Contains("ID_Jadwal") Then dgvAdmin.Columns("ID_Jadwal").Visible = False
            dgvAdmin.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvAdmin.SelectionMode = DataGridViewSelectionMode.FullRowSelect

            ' Kosongkan seleksi saat pertama kali dimuat
            dgvAdmin.ClearSelection()
            BersihkanForm()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat Tabel Jadwal! " & ex.Message, "Error View", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================================================
    ' FITUR SELEKSI ROW & KLIK AREA KOSONG
    ' ===============================================================
    ' ===============================================================
    ' FITUR SELEKSI ROW & KLIK AREA KOSONG
    ' ===============================================================
    Private Sub dgvAdmin_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAdmin.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvAdmin.Rows(e.RowIndex)

            ' PENGAMAN: Cegah error saat Admin mengklik baris kosong di paling bawah tabel
            If row.IsNewRow OrElse IsDBNull(row.Cells("ID_Jadwal").Value) Then
                dgvAdmin.ClearSelection()
                BersihkanForm()
                Return ' Langsung keluar dari fungsi, jangan proses baris di bawahnya
            End If

            ' Simpan ID rahasia untuk Update/Delete
            selectedJadwalID = Convert.ToInt32(row.Cells("ID_Jadwal").Value)

            ' Tarik data dari tabel dan paksa dropdown untuk memilih teks yang sesuai
            cmb_hari.Text = row.Cells("Hari").Value.ToString()
            cmb_waktu.Text = row.Cells("Jam_Mulai").Value.ToString() & " - " & row.Cells("Jam_Selesai").Value.ToString()
            cmb_matakuliah.Text = row.Cells("Matkul").Value.ToString()
            cmb_dosen.Text = row.Cells("Dosen").Value.ToString()
            cmb_ruang.Text = row.Cells("Ruang").Value.ToString()
            cmbStatus.Text = row.Cells("Status").Value.ToString()
        End If
    End Sub

    ' Jika admin klik area abu-abu kosong di dalam grid
    Private Sub dgvAdmin_MouseDown(sender As Object, e As MouseEventArgs) Handles dgvAdmin.MouseDown
        Dim hit As DataGridView.HitTestInfo = dgvAdmin.HitTest(e.X, e.Y)
        ' Jika yang diklik BUKAN baris data
        If hit.Type = DataGridViewHitTestType.None OrElse hit.Type = DataGridViewHitTestType.ColumnHeader Then
            dgvAdmin.ClearSelection()
            BersihkanForm()
        End If
    End Sub

    ' ===============================================================
    ' ALGORITMA REKURSIF & PENGECEKAN DUPLIKAT
    ' ===============================================================
    Private Function IsRuangTerpakai(idHari As Integer, jamMulai As String, idRuang As String) As Boolean
        Dim terpakai As Boolean = False
        Using conn As New SqlConnection(connString)
            Dim query As String = "SELECT COUNT(*) FROM Tabel_Jadwal WHERE ID_Hari = @Hari AND Jam_Mulai = @Jam AND ID_Ruang = @Ruang"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@Hari", idHari)
            cmd.Parameters.AddWithValue("@Jam", jamMulai)
            cmd.Parameters.AddWithValue("@Ruang", idRuang)
            conn.Open()
            If Convert.ToInt32(cmd.ExecuteScalar()) > 0 Then terpakai = True
        End Using
        Return terpakai
    End Function

    Private Function IsJadwalDuplikatIdentik(idHari As Integer, jamMulai As String, idMatkul As String, idDosen As String, idRuang As String) As Boolean
        Dim identik As Boolean = False
        Using conn As New SqlConnection(connString)
            Dim query As String = "SELECT COUNT(*) FROM Tabel_Jadwal WHERE ID_Hari = @Hari AND Jam_Mulai = @Jam AND ID_Matkul = @Matkul AND ID_Dosen = @Dosen AND ID_Ruang = @Ruang"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@Hari", idHari)
            cmd.Parameters.AddWithValue("@Jam", jamMulai)
            cmd.Parameters.AddWithValue("@Matkul", idMatkul)
            cmd.Parameters.AddWithValue("@Dosen", idDosen)
            cmd.Parameters.AddWithValue("@Ruang", idRuang)
            conn.Open()
            If Convert.ToInt32(cmd.ExecuteScalar()) > 0 Then identik = True
        End Using
        Return identik
    End Function

    Private Function AlgoritmaRekursif(hariCek As Integer, jamMulai As String, idRuang As String) As String
        If hariCek > 5 Then Return "PENUH"
        If Not IsRuangTerpakai(hariCek, jamMulai, idRuang) Then Return hariCek.ToString()
        Return AlgoritmaRekursif(hariCek + 1, jamMulai, idRuang)
    End Function

    Private Function AlgoritmaBacktrack(hariAwal As Integer, idRuang As String) As String
        Dim daftarJamSOP As String() = {"08:00:00", "10:30:00", "13:00:00", "15:30:00", "18:00:00"}
        For Each jamCek In daftarJamSOP
            If Not IsRuangTerpakai(hariAwal, jamCek, idRuang) Then Return jamCek
        Next
        Return "GAGAL"
    End Function

    ' ===============================================================
    ' TOMBOL CRUD: TAMBAH, UPDATE, HAPUS
    ' ===============================================================
    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If cmb_hari.SelectedIndex = -1 OrElse cmb_waktu.SelectedIndex = -1 OrElse cmb_matakuliah.SelectedIndex = -1 OrElse cmb_ruang.SelectedIndex = -1 OrElse cmbStatus.SelectedIndex = -1 Then
            MessageBox.Show("Harap isi semua inputan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idHariPilihan As Integer = Convert.ToInt32(cmb_hari.SelectedValue)
        Dim waktuSplit As String() = cmb_waktu.Text.Split("-"c)
        Dim jamMulai As String = waktuSplit(0).Trim() & ":00"
        Dim jamSelesai As String = waktuSplit(1).Trim() & ":00"
        Dim idRuang As String = cmb_ruang.SelectedValue.ToString()
        Dim idMatkul As String = cmb_matakuliah.SelectedValue.ToString()
        Dim idDosen As String = cmb_dosen.SelectedValue.ToString()

        ' CEGAH DATA KEMBAR IDENTIK
        If IsJadwalDuplikatIdentik(idHariPilihan, jamMulai, idMatkul, idDosen, idRuang) Then
            MessageBox.Show("Gagal Ditambahkan! Jadwal ini persis sama (Hari, Jam, Matkul, Dosen, Ruang) dengan yang sudah ada di Database.", "Duplikat Terdeteksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' CEK BENTROK REKURSIF
        If IsRuangTerpakai(idHariPilihan, jamMulai, idRuang) Then
            Dim hasilRekursif As String = AlgoritmaRekursif(idHariPilihan + 1, jamMulai, idRuang)
            If hasilRekursif <> "PENUH" Then
                Dim namaHariSaran As String = cmb_hari.GetItemText(cmb_hari.Items(Convert.ToInt32(hasilRekursif) - 1))
                MessageBox.Show("Ruangan Penuh! Sistem menyarankan memindahkan ke hari: " & namaHariSaran, "Saran AI", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            Else
                Dim hasilBacktrack As String = AlgoritmaBacktrack(idHariPilihan, idRuang)
                If hasilBacktrack <> "GAGAL" Then
                    MessageBox.Show("Seminggu Penuh! Sistem menyarankan jam terdekat di hari yang sama: " & hasilBacktrack.Substring(0, 5), "Saran AI", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Ruangan ini full 100% dari pagi sampai malam.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
                Return
            End If
        End If

        Using conn As New SqlConnection(connString)
            Dim query As String = "INSERT INTO Tabel_Jadwal (ID_Hari, Jam_Mulai, Jam_Selesai, ID_Matkul, ID_Dosen, ID_Ruang, Status_Kelas) VALUES (@Hari, @Mulai, @Selesai, @Matkul, @Dosen, @Ruang, @Status)"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@Hari", idHariPilihan)
            cmd.Parameters.AddWithValue("@Mulai", jamMulai)
            cmd.Parameters.AddWithValue("@Selesai", jamSelesai)
            cmd.Parameters.AddWithValue("@Matkul", idMatkul)
            cmd.Parameters.AddWithValue("@Dosen", idDosen)
            cmd.Parameters.AddWithValue("@Ruang", idRuang)
            cmd.Parameters.AddWithValue("@Status", cmbStatus.Text)
            conn.Open()
            cmd.ExecuteNonQuery()
        End Using

        MessageBox.Show("Jadwal Ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        LoadDataTabelUtama()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If selectedJadwalID = 0 Then
            MessageBox.Show("Pilih jadwal di tabel terlebih dahulu untuk di-Update!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim waktuSplit As String() = cmb_waktu.Text.Split("-"c)
        Using conn As New SqlConnection(connString)
            Dim query As String = "UPDATE Tabel_Jadwal SET ID_Hari=@Hari, Jam_Mulai=@Mulai, Jam_Selesai=@Selesai, ID_Matkul=@Matkul, ID_Dosen=@Dosen, ID_Ruang=@Ruang, Status_Kelas=@Status WHERE ID_Jadwal=@ID"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@Hari", cmb_hari.SelectedValue)
            cmd.Parameters.AddWithValue("@Mulai", waktuSplit(0).Trim() & ":00")
            cmd.Parameters.AddWithValue("@Selesai", waktuSplit(1).Trim() & ":00")
            cmd.Parameters.AddWithValue("@Matkul", cmb_matakuliah.SelectedValue)
            cmd.Parameters.AddWithValue("@Dosen", cmb_dosen.SelectedValue)
            cmd.Parameters.AddWithValue("@Ruang", cmb_ruang.SelectedValue)
            cmd.Parameters.AddWithValue("@Status", cmbStatus.Text)
            cmd.Parameters.AddWithValue("@ID", selectedJadwalID)

            conn.Open()
            cmd.ExecuteNonQuery()
        End Using

        MessageBox.Show("Data Terpilih Berhasil Diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        LoadDataTabelUtama()
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If selectedJadwalID = 0 Then
            MessageBox.Show("Pilih jadwal di tabel yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Yakin ingin menghapus jadwal ini secara permanen?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Using conn As New SqlConnection(connString)
                Dim query As String = "DELETE FROM Tabel_Jadwal WHERE ID_Jadwal=@ID"
                Dim cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@ID", selectedJadwalID)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Data Terhapus! Kolom otomatis merapat ke atas.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadDataTabelUtama() ' Begitu di-load ulang, tabel akan otomatis mengisi kekosongan (baris bergeser naik)
        End If
    End Sub

End Class