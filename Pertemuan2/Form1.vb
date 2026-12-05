Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If String.IsNullOrWhiteSpace(txtNAMA.Text) Then
            txtNAMA.Text = "Jordan Immanuel Munthe"
        End If

        If String.IsNullOrWhiteSpace(txtNIM.Text) Then
            txtNIM.Text = "231712110"
        End If
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblNAMA.Click

    End Sub

    Private Sub lblNIM_Click(sender As Object, e As EventArgs) Handles lblNIM.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnTAMPILKAN.Click
        MessageBox.Show("Halo Dunia!" & vbCrLf &
                        "Nama : " & txtNAMA.Text.Trim() & vbCrLf &
                        "NIM  : " & txtNIM.Text.Trim() & vbCrLf &
                        "KOM  : " & txtKOM.Text.Trim(),
                        "Profil Mahasiswa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)
    End Sub

    Private Sub txtNAMA_TextChanged(sender As Object, e As EventArgs) Handles txtNAMA.TextChanged

    End Sub

    Private Sub btnHAPUS_Click(sender As Object, e As EventArgs) Handles btnHAPUS.Click
        txtNAMA.Clear()
        txtNIM.Clear()
        txtKOM.Clear()
        txtNAMA.Focus()
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKELUAR.Click
        Me.Close()
    End Sub
End Class