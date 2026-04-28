Public Class AdminForm

    Private Sub AdminForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshTabel()
    End Sub

    Sub RefreshTabel()
        dgvAdmin.DataSource = MainForm.DT_Jadwal
    End Sub


    Private Function ValidasiInput() As Boolean
        ' Trim() berfungsi menghapus spasi awal/akhir. Jadi kalau admin cuma ngetik spasi, tetap dianggap kosong.
        If txtJam.Text.Trim() = "" OrElse txtMatkul.Text.Trim() = "" OrElse txtDosen.Text.Trim() = "" OrElse txtRuang.Text.Trim() = "" OrElse cmbStatus.Text.Trim() = "" Then
            MessageBox.Show("Gagal! Semua kolom harus diisi. Tidak boleh ada data yang kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False ' Artinya validasi gagal
        End If
        Return True ' Artinya validasi sukses, semua terisi
    End Function


    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        ' Panggil satpam pengecek dulu sebelum nambah
        If ValidasiInput() = True Then
            MainForm.DT_Jadwal.Rows.Add(txtJam.Text, txtMatkul.Text, txtDosen.Text, txtRuang.Text, cmbStatus.Text)
            MessageBox.Show("Jadwal Berhasil Ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Bersihkan()
        End If
    End Sub

    Private Sub dgvAdmin_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAdmin.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvAdmin.Rows(e.RowIndex)
            txtJam.Text = row.Cells(0).Value.ToString()
            txtMatkul.Text = row.Cells(1).Value.ToString()
            txtDosen.Text = row.Cells(2).Value.ToString()
            txtRuang.Text = row.Cells(3).Value.ToString()
            cmbStatus.Text = row.Cells(4).Value.ToString()
        End If
    End Sub


    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        ' 1. Cek apakah ada data di tabel yang sedang dipilih
        If dgvAdmin.CurrentRow IsNot Nothing Then

            ' 2. Panggil satpam pengecek agar admin tidak mengosongkan data saat update
            If ValidasiInput() = True Then
                Dim i As Integer = dgvAdmin.CurrentRow.Index
                MainForm.DT_Jadwal.Rows(i)(0) = txtJam.Text
                MainForm.DT_Jadwal.Rows(i)(1) = txtMatkul.Text
                MainForm.DT_Jadwal.Rows(i)(2) = txtDosen.Text
                MainForm.DT_Jadwal.Rows(i)(3) = txtRuang.Text
                MainForm.DT_Jadwal.Rows(i)(4) = cmbStatus.Text

                MessageBox.Show("Data berhasil diupdate!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Bersihkan() ' Langsung bersihkan kotak input biar rapi
            End If
        Else
            MessageBox.Show("Pilih jadwal di tabel terlebih dahulu sebelum mengupdate!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        ' Cek apakah ada baris yang dipilih
        If dgvAdmin.CurrentRow IsNot Nothing Then

            ' Munculkan popup konfirmasi Yes / No
            Dim konfirmasi As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus jadwal ini? Data yang dihapus tidak bisa dikembalikan.", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            ' Jika Admin menekan tombol YES, baru data dieksekusi hapus
            If konfirmasi = DialogResult.Yes Then
                MainForm.DT_Jadwal.Rows.RemoveAt(dgvAdmin.CurrentRow.Index)
                MessageBox.Show("Data berhasil dihapus!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Bersihkan() ' Langsung bersihkan kotak input
            End If

        Else
            MessageBox.Show("Pilih jadwal di tabel terlebih dahulu yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Sub Bersihkan()
        txtJam.Clear()
        txtMatkul.Clear()
        txtDosen.Clear()
        txtRuang.Clear()
        cmbStatus.SelectedIndex = -1 ' Mengosongkan pilihan combo box
    End Sub

End Class