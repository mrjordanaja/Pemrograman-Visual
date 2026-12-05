' Author: Jordan Immanuel Munthe (231712110)
Imports System.IO

Public Class Form1

    Private Sub LoadStatusImage(relativePath As String)
        Dim fullPath As String = Path.Combine(Application.StartupPath, relativePath)

        If Not File.Exists(fullPath) Then
            MessageBox.Show("File gambar tidak ditemukan: " & relativePath,
                            "Peringatan - Jordan Immanuel Munthe (231712110)",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If

        Dim oldImage As Image = picImage.Image
        Using fs As New FileStream(fullPath, FileMode.Open, FileAccess.Read)
            Using tempImg As Image = Image.FromStream(fs)
                picImage.Image = New Bitmap(tempImg)
            End Using
        End Using

        If oldImage IsNot Nothing Then
            oldImage.Dispose()
        End If
    End Sub

    Private Sub btnInput_Click(sender As Object, e As EventArgs) Handles btnInput.Click
        Dim nilai As Integer

        If Not Integer.TryParse(txtNilai.Text.Trim(), nilai) Then
            MessageBox.Show("Masukkan dalam bentuk angka")
            txtNilai.Focus()
            Return
        End If

        If nilai < 0 OrElse nilai > 100 Then
            MessageBox.Show("Masukkan Nilai 0-100")
            txtNilai.Focus()
            Return
        End If

        If nilai <= 50 Then
            LoadStatusImage(Path.Combine("Asset", "1.jpg"))
        ElseIf nilai <= 70 Then
            LoadStatusImage(Path.Combine("Asset", "2.jpg"))
        Else
            LoadStatusImage(Path.Combine("Asset", "3.jpg"))
        End If
    End Sub

    Private Sub txtNilai_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNilai.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub picImage_Click(sender As Object, e As EventArgs) Handles picImage.Click

    End Sub

    Private Sub txtNilai_TextChanged(sender As Object, e As EventArgs) Handles txtNilai.TextChanged

    End Sub

End Class