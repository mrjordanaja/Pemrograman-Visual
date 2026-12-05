# Komponen Visual dalam Pemrograman Visual

---

## 1. Pengertian Control dalam Visual Studio
**Control** adalah elemen antarmuka pengguna (*User Interface* / UI) yang digunakan untuk membangun tampilan dan fungsi aplikasi di Visual Studio. Control memungkinkan pengguna berinteraksi dengan aplikasi melalui berbagai jenis input maupun output yang tersedia di jendela **Toolbox**.

---

## 2. Jenis-Jenis Komponen Visual Dasar

### Form
**Form** adalah jendela atau wadah utama tempat meletakkan berbagai komponen visual dalam aplikasi Visual Basic. Form berfungsi sebagai area kerja utama tempat pengguna berinteraksi dengan objek-objek seperti tombol, label, kotak teks, dan kontrol lainnya.

### Button (Command Button)
**Button** adalah tombol perintah yang berfungsi menjalankan aksi atau kode program tertentu saat diklik oleh pengguna, misalnya tombol `OK`, `Cancel`, `Exit`, atau `Apply`.

### Label
**Label** digunakan untuk menampilkan teks statis sebagai keterangan atau informasi pada form. Label umumnya berfungsi menjelaskan maksud dari kolom input atau komponen lain di sekitarnya.

### TextBox
**TextBox** adalah kotak teks yang memungkinkan pengguna memasukkan, menampilkan, atau mengedit data teks secara langsung saat aplikasi berjalan.

---

## 3. Properti Penting Form dan Komponen
Setiap komponen memiliki **Properties** untuk mengatur identitas, tampilan, dan perilakunya:

| Nama Properti | Keterangan / Fungsi |
| :--- | :--- |
| **`Name`** | Identitas unik komponen yang dipakai di dalam kode program untuk pemanggilan objek. |
| **`Text`** | Teks yang ditampilkan dan terlihat langsung oleh pengguna pada komponen atau judul Form. |
| **`StartPosition`** | *(Khusus Form)* Menentukan posisi awal munculnya Form di layar saat aplikasi dijalankan. |
| **`BackColor`** | Mengatur warna latar belakang komponen atau Form. |
| **`ForeColor`** | Mengatur warna teks pada komponen. |
| **`Font`** | Mengatur jenis huruf, ukuran, dan gaya tulisan (seperti *Bold* atau *Italic*). |
| **`Enabled`** | Menentukan apakah komponen aktif dan dapat digunakan/diklik oleh pengguna (`True`/`False`). |
| **`Visible`** | Menentukan apakah komponen ditampilkan atau disembunyikan pada Form (`True`/`False`). |

---

## 4. Event dalam Pemrograman Visual
**Event** adalah peristiwa atau kejadian yang terjadi pada suatu komponen dan dapat memicu eksekusi blok kode program. Event muncul akibat interaksi pengguna (seperti klik mouse atau pengetikan) maupun perubahan status pada aplikasi.

Contoh penulisan struktur event klik pada komponen `Button` bernama `btnSimpan`:

```vbnet
Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
    ' Kode aksi yang dijalankan ketika tombol diklik
End Sub
