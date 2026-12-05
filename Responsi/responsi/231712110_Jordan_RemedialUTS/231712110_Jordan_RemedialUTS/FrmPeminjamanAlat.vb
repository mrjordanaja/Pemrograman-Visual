Public Class FrmPeminjamanAlat
    ' List untuk menyimpan data alat di memori tanpa database
    Private listAlat As New List(Of AlatLab)

    Private Sub FrmPeminjamanAlat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Mengisi ComboBox dan List dari array ModInventaris menggunakan perulangan
            cboAlat.Items.Clear()
            listAlat.Clear()

            For Each nama As String In DaftarNamaAlat
                cboAlat.Items.Add(nama)
                Dim awal As Integer = StokAwal(nama)
                ' Stok awal, tersedia sama dengan stok awal, dipinjam = 0
                listAlat.Add(New AlatLab(nama, awal, awal, 0))
            Next

            ' Menghubungkan List dengan DataGridView melalui BindingSource
            bsAlat.DataSource = listAlat
            dgvAlat.DataSource = bsAlat

            ' Mengatur tampilan kolom dan sifat grid
            AturTampilanGrid()

            ' Kosongkan pilihan dan input awal
            cboAlat.SelectedIndex = -1
            txtJumlah.Clear()

            ' Hitung dan tampilkan total unit dipinjam (0 unit)
            HitungTotalDipinjam()

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan saat memuat form: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AturTampilanGrid()
        ' Urutan kolom: Nama Alat, Stok Awal, Tersedia, Dipinjam
        If dgvAlat.Columns.Count >= 4 Then
            dgvAlat.Columns(0).HeaderText = "Nama Alat"
            dgvAlat.Columns(1).HeaderText = "Stok Awal"
            dgvAlat.Columns(2).HeaderText = "Tersedia"
            dgvAlat.Columns(3).HeaderText = "Dipinjam"

            ' Kolom angka diatur rata kanan
            dgvAlat.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvAlat.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvAlat.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        End If

        ' Mencegah pengeditan, penambahan, dan penghapusan baris langsung dari DataGridView
        dgvAlat.AllowUserToAddRows = False
        dgvAlat.AllowUserToDeleteRows = False
        dgvAlat.ReadOnly = True
    End Sub

    Private Sub HitungTotalDipinjam()
        Dim total As Integer = 0
        ' Menjumlahkan semua kolom Dipinjam menggunakan For Each
        For Each item As AlatLab In listAlat
            total += item.Dipinjam
        Next
        lblTotalDipinjam.Text = total.ToString() & " unit"
    End Sub

    Private Function ValidasiInput() As Boolean
        Dim isValid As Boolean = True
        errInput.Clear()

        ' Validasi pilihan alat di ComboBox
        If cboAlat.SelectedIndex = -1 Then
            errInput.SetError(cboAlat, "Pilih alat terlebih dahulu!")
            isValid = False
        End If

        ' Validasi TextBox jumlah menggunakan Integer.TryParse (wajib bilangan bulat positif)
        Dim jumlahInput As Integer
        If String.IsNullOrWhiteSpace(txtJumlah.Text) OrElse Not Integer.TryParse(txtJumlah.Text, jumlahInput) OrElse jumlahInput <= 0 Then
            errInput.SetError(txtJumlah, "Masukkan jumlah berupa angka bulat positif!")
            isValid = False
        End If

        Return isValid
    End Function

    Private Sub btnPinjam_Click(sender As Object, e As EventArgs) Handles btnPinjam.Click
        Try
            errInput.Clear()

            ' Cek validasi input kosong / format salah
            If Not ValidasiInput() Then
                Return
            End If

            Dim namaPilihan As String = cboAlat.SelectedItem.ToString()
            Dim jumlahPinjam As Integer = Convert.ToInt32(txtJumlah.Text)

            ' Cari alat menggunakan perulangan atas List
            Dim targetAlat As AlatLab = Nothing
            For Each item As AlatLab In listAlat
                If item.NamaAlat = namaPilihan Then
                    targetAlat = item
                    Exit For
                End If
            Next

            If targetAlat IsNot Nothing Then
                ' Tolak jika jumlah pinjam melebihi stok Tersedia
                If jumlahPinjam > targetAlat.Tersedia Then
                    errInput.SetError(txtJumlah, "Jumlah melebihi stok yang tersedia (" & targetAlat.Tersedia & ")!")
                    MessageBox.Show("Peminjaman ditolak karena melebihi stok tersedia!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                ' Proses peminjaman: Tersedia berkurang, Dipinjam bertambah
                targetAlat.Tersedia -= jumlahPinjam
                targetAlat.Dipinjam += jumlahPinjam

                ' Perbarui tabel dan total
                bsAlat.ResetBindings(False)
                HitungTotalDipinjam()

                ' Bersihkan input dan error setelah sukses
                cboAlat.SelectedIndex = -1
                txtJumlah.Clear()
                errInput.Clear()
            End If

        Catch ex As Exception
            MessageBox.Show("Terjadi error pada proses peminjaman: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnKembalikan_Click(sender As Object, e As EventArgs) Handles btnKembalikan.Click
        Try
            errInput.Clear()

            ' Cek validasi input kosong / format salah
            If Not ValidasiInput() Then
                Return
            End If

            Dim namaPilihan As String = cboAlat.SelectedItem.ToString()
            Dim jumlahKembali As Integer = Convert.ToInt32(txtJumlah.Text)

            ' Cari alat menggunakan perulangan atas List
            Dim targetAlat As AlatLab = Nothing
            For Each item As AlatLab In listAlat
                If item.NamaAlat = namaPilihan Then
                    targetAlat = item
                    Exit For
                End If
            Next

            If targetAlat IsNot Nothing Then
                ' Tolak jika jumlah pengembalian melebihi jumlah yang sedang Dipinjam
                If jumlahKembali > targetAlat.Dipinjam Then
                    errInput.SetError(txtJumlah, "Jumlah pengembalian melebihi yang sedang dipinjam (" & targetAlat.Dipinjam & ")!")
                    MessageBox.Show("Pengembalian ditolak karena melebihi jumlah yang dipinjam!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                ' Proses pengembalian: Tersedia bertambah, Dipinjam berkurang
                targetAlat.Tersedia += jumlahKembali
                targetAlat.Dipinjam -= jumlahKembali

                ' Perbarui tabel dan total
                bsAlat.ResetBindings(False)
                HitungTotalDipinjam()

                ' Bersihkan input dan error setelah sukses
                cboAlat.SelectedIndex = -1
                txtJumlah.Clear()
                errInput.Clear()
            End If

        Catch ex As Exception
            MessageBox.Show("Terjadi error pada proses pengembalian: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Try
            ' Meminta konfirmasi Yes/No
            Dim result As DialogResult = MessageBox.Show("Kembalikan seluruh stok ke kondisi awal?", "Reset Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                ' Mengembalikan stok ke kondisi awal
                For Each item As AlatLab In listAlat
                    item.StokAwal = StokAwal(item.NamaAlat)
                    item.Tersedia = item.StokAwal
                    item.Dipinjam = 0
                Next

                ' Bersihkan input dan error
                cboAlat.SelectedIndex = -1
                txtJumlah.Clear()
                errInput.Clear()

                ' Perbarui tabel dan total
                bsAlat.ResetBindings(False)
                HitungTotalDipinjam()
            End If
            ' Jika No, form dibiarkan tidak berubah

        Catch ex As Exception
            MessageBox.Show("Terjadi error saat mereset data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class