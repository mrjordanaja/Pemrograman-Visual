# Modul, Fungsi, Array, dan Koleksi Data

## 1. Modul (`Module`)
**Modul** adalah bagian dari program yang digunakan untuk mengelompokkan kode berdasarkan fungsi atau kebutuhan tertentu. Dengan menggunakan `Module`, kode program dapat dipisahkan dari kode `Form` sehingga struktur aplikasi menjadi lebih rapi, modular, dan mudah dikelola.

```vbnet
Module ModPerhitungan
    ' Tempat untuk menulis fungsi, prosedur,
    ' dan variabel sesuai kebutuhan
End Module
```

### Access Modifier (`Public` vs `Private`)
**Access Modifier** mengatur tingkat hak akses terhadap variabel, prosedur, atau fungsi di dalam modul:

| Access Modifier | Tingkat Akses | Keterangan |
| :--- | :--- | :--- |
| **`Public`** | Global (Antar-Form/Modul) | Dapat diakses oleh bagian program lain (seperti `Form1.vb`) yang memiliki akses ke modul tersebut. |
| **`Private`** | Lokal (Internal Modul) | Hanya dapat diakses dari dalam modul tempat anggota tersebut dideklarasikan. |

**Contoh Penerapan `Public` dan `Private`:**
```vbnet
Module ModPerhitungan
    Public nilai As Integer = 80      ' Bisa diakses dari Form1.vb
    Private hasil As Integer = 100    ' Hanya bisa diakses di dalam ModPerhitungan
End Module
```

```vbnet
' Pemanggilan di Form1.vb
MessageBox.Show(nilai.ToString())     ' Berhasil dijalankan
```

---

## 2. Procedure (`Sub`) dan Fungsi (`Function`)

### A. Procedure (`Sub`)
**Procedure** adalah sekumpulan perintah yang dibuat untuk menjalankan tugas tertentu tanpa mengembalikan nilai, dan dapat dipanggil kapan saja ketika diperlukan. Pada VB.NET, procedure dideklarasikan menggunakan kata kunci `Sub`.

```vbnet
Module ModPerhitungan
    Public Sub TampilkanPesan()
        MessageBox.Show("Halo dari Procedure!")
    End Sub
End Module
```

**Cara Pemanggilan:**
```vbnet
TampilkanPesan()
```

### B. Fungsi (`Function`)
**Function** adalah blok kode yang digunakan untuk melakukan suatu proses perhitungan atau logika dan **mengembalikan nilai** (`Return`). Function digunakan ketika hasil dari suatu proses perlu diolah atau dipakai kembali oleh bagian program lain.

```vbnet
Module ModPerhitungan
    Public Function HitungLuas(panjang As Integer, lebar As Integer) As Integer
        Return panjang * lebar
    End Function
End Module
```

---

## 3. Array
**Array** adalah struktur data yang digunakan untuk menyimpan beberapa nilai dalam satu variabel dengan tipe data yang sama dan ukuran tetap. Setiap elemen diakses menggunakan indeks yang dimulai dari **`0`** pada VB.NET.

### A. Array Satu Dimensi
Menyimpan sekumpulan data secara linier dalam satu baris dan diakses menggunakan satu indeks.

```vbnet
Dim nilai() As Integer = {10, 20, 30, 40, 50}
Console.WriteLine(nilai(2)) ' Output: 30
```

### B. Array Dua Dimensi
Menyimpan data dalam bentuk matriks (baris dan kolom), di mana setiap baris memiliki jumlah kolom yang sama.

```vbnet
Dim data(,) As Integer = {
    {10, 20, 30},
    {40, 50, 60},
    {70, 80, 90}
}
Console.WriteLine(data(1, 2)) ' Output: 60 (Baris indeks 1, Kolom indeks 2)
```

### C. Array Multi-Dimensi (3 Dimensi)
Struktur array yang memiliki tiga dimensi (kedalaman, baris, dan kolom).

```vbnet
Dim data(,,) As Integer = {
    {{1, 2, 3}, {4, 5, 6}, {7, 8, 9}},
    {{10, 11, 12}, {13, 14, 15}, {16, 17, 18}}
}
Console.WriteLine(data(1, 2, 0)) ' Output: 16
```

---

## 4. Koleksi Data
**Koleksi Data** adalah struktur data untuk menyimpan, menambah, menghapus, mengakses, mencari, dan mengiterasi sekumpulan objek atau nilai. Berbeda dengan Array standar yang ukurannya tetap, sebagian besar Koleksi Data dapat bertambah atau berkurang ukurannya secara dinamis.

### Perbandingan Jenis Koleksi Data

| Jenis Koleksi | Karakteristik Utama | Pengaksesan Elemen |
| :--- | :--- | :--- |
| **Array** | Ukuran tetap (statis), elemen bertipe data sama. | Menggunakan indeks numerik (mulai dari `0`). |
| **List (`List(Of T)`)** | Ukuran dinamis (dapat ditambah/dihapus), elemen bertipe data sama. | Menggunakan indeks numerik (mulai dari `0`). |
| **Dictionary (`Dictionary(Of TKey, TValue)`)** | Menyimpan pasangan `Key-Value`; setiap `Key` wajib bersifat unik. | Menggunakan `Key` sebagai identitas. |
| **Set (`HashSet(Of T)`)** | Menyimpan data unik tanpa duplikasi; elemen bertipe data sama. | Tidak memiliki indeks. |

### Contoh Kode Jenis Koleksi Data (VB.NET)

#### 1. Array
```vbnet
Dim nilai() As Integer = {10, 20, 30, 40, 50}
Console.WriteLine(nilai(0)) ' Output: 10
```

#### 2. List (`List(Of Integer)`)
```vbnet
Dim angka As New List(Of Integer)
angka.Add(10)
angka.Add(20)
angka.Add(30)
Console.WriteLine(angka(0)) ' Output: 10
```

#### 3. Dictionary (`Dictionary(Of String, String)`)
```vbnet
Dim mhs As New Dictionary(Of String, String)
mhs.Add("NIM", "241712051")
mhs.Add("Nama", "Nadya")
mhs.Add("Prodi", "Sistem Informasi")
Console.WriteLine(mhs("Nama")) ' Output: Nadya
```

#### 4. Set (`HashSet(Of Integer)`)
```vbnet
Dim angka As New HashSet(Of Integer)
angka.Add(10)
angka.Add(20)
angka.Add(20) ' Tidak akan ditambahkan karena duplikat
Console.WriteLine(angka.Count) ' Output: 2
```
````[cite: 51, 53, 54, 55, 56, 57, 58, 59, 60, 61]
