Public Class AlatLab
    Property NamaAlat As String
    Property StokAwal As Integer
    Property Tersedia As Integer
    Property Dipinjam As Integer

    ' Constructor untuk inisialisasi objek
    Public Sub New(nama As String, awal As Integer, tersedia As Integer, dipinjam As Integer)
        NamaAlat = nama
        StokAwal = awal
        Me.Tersedia = tersedia
        Me.Dipinjam = dipinjam
    End Sub
End Class