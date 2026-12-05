<div align="center">

# PERTEMUAN 03
### Operator, Struktur Pengendalian, dan Validasi Input (VB.NET)

**Jordan Immanuel Munthe** — **231712110**

</div>

---

## 1. Deskripsi Praktikum

Praktikum ini berfokus pada penerapan logika komputasi dan kendali alur eksekusi program pada arsitektur **Windows Forms** menggunakan bahasa **Visual Basic .NET (VB.NET)** oleh **Jordan Immanuel Munthe (231712110)**.

Studi kasus yang digunakan adalah sistem evaluasi nilai berdasarkan rentang skor. Program dilengkapi dengan validasi input untuk memastikan data yang dimasukkan berupa angka dan berada pada rentang **0 – 100**.

Selain itu, program juga menerapkan manipulasi aset gambar secara *runtime* berdasarkan hasil evaluasi nilai.

---

## 2. Arsitektur Komponen Visual (UI Controls)

| Kontrol UI | Identitas `(Name)` | Properti Kunci | Deskripsi Fungsional |
| :--- | :--- | :--- | :--- |
| **PictureBox** | `picImage` | `SizeMode: Zoom` | Menampilkan gambar berdasarkan hasil evaluasi nilai |
| **TextBox** | `txtNilai` | `Text: ""` | Tempat memasukkan nilai numerik |
| **Button** | `btnInput` | `Text: "Input"` | Menjalankan proses validasi dan evaluasi nilai |

---

## 3. Logika Kode (`Form1.vb`)

```vb
' Author: Jordan Immanuel Munthe (231712110)
Public Class Form1

    Private Sub btnInput_Click(sender As Object, e As EventArgs) Handles btnInput.Click
        Dim nilai As Integer

        ' Validasi format numerik
        If Not Integer.TryParse(txtNilai.Text, nilai) Then
            MessageBox.Show("Masukkan dalam bentuk angka")
            txtNilai.Focus()
            Return
        End If

        ' Validasi jangkauan nilai 0 - 100
        If nilai < 0 OrElse nilai > 100 Then
            MessageBox.Show("Masukkan Nilai 0-100")
            txtNilai.Focus()
            Return
        End If

        ' Struktur pengkondisian pemilihan aset
        If nilai <= 50 Then
            picImage.Image = Image.FromFile("Asset\1.jpg")
        ElseIf nilai <= 70 Then
            picImage.Image = Image.FromFile("Asset\2.jpg")
        Else
            picImage.Image = Image.FromFile("Asset\3.jpg")
        End If
    End Sub

    Private Sub txtNilai_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNilai.KeyPress
        ' Restriksi karakter: hanya menerima angka dan tombol kontrol
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

End Class
