' Author: Jordan Immanuel Munthe (231712110)
Public Class Form1
    Private ReadOnly nilai2D As Integer(,) = {
        {10, 20},
        {30, 40}
    }

    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        'MessageBox.Show("Hasil: " & hitung(Val(txtLebar.Text), Val(txtPanjang.Text)).ToString())

        'For i As Integer = 0 To nilai.Length - 1
        'lstNilai.Items.Add("Nilai ke-" & (i + 1) & ": " & nilai(i).ToString())
        'Next

        MessageBox.Show(nilai2D(0, 1).ToString(),
                        "Nilai 2D - Jordan Immanuel Munthe (231712110)",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)
    End Sub
End Class