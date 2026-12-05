<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPeminjamanAlat
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        cboAlat = New ComboBox()
        txtJumlah = New TextBox()
        btnPinjam = New Button()
        btnKembalikan = New Button()
        btnReset = New Button()
        Label1 = New Label()
        Label2 = New Label()
        dgvAlat = New DataGridView()
        lblTotalDipinjam = New Label()
        Label3 = New Label()
        errInput = New ErrorProvider(components)
        bsAlat = New BindingSource(components)
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        CType(dgvAlat, ComponentModel.ISupportInitialize).BeginInit()
        CType(errInput, ComponentModel.ISupportInitialize).BeginInit()
        CType(bsAlat, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' cboAlat
        ' 
        cboAlat.DropDownStyle = ComboBoxStyle.DropDownList
        cboAlat.FormattingEnabled = True
        cboAlat.Location = New Point(177, 91)
        cboAlat.Name = "cboAlat"
        cboAlat.Size = New Size(317, 33)
        cboAlat.TabIndex = 0
        ' 
        ' txtJumlah
        ' 
        txtJumlah.Location = New Point(177, 160)
        txtJumlah.Name = "txtJumlah"
        txtJumlah.Size = New Size(150, 31)
        txtJumlah.TabIndex = 1
        ' 
        ' btnPinjam
        ' 
        btnPinjam.Location = New Point(543, 91)
        btnPinjam.Name = "btnPinjam"
        btnPinjam.Size = New Size(112, 34)
        btnPinjam.TabIndex = 2
        btnPinjam.Text = "Pinjam"
        btnPinjam.UseVisualStyleBackColor = True
        ' 
        ' btnKembalikan
        ' 
        btnKembalikan.Location = New Point(706, 91)
        btnKembalikan.Name = "btnKembalikan"
        btnKembalikan.Size = New Size(112, 34)
        btnKembalikan.TabIndex = 3
        btnKembalikan.Text = "Kembalikan"
        btnKembalikan.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(855, 91)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(112, 34)
        btnReset.TabIndex = 4
        btnReset.Text = "Reset Data"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(59, 91)
        Label1.Name = "Label1"
        Label1.Size = New Size(43, 25)
        Label1.TabIndex = 5
        Label1.Text = "Alat"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(59, 160)
        Label2.Name = "Label2"
        Label2.Size = New Size(112, 25)
        Label2.TabIndex = 6
        Label2.Text = "Jumlah (unit)"
        ' 
        ' dgvAlat
        ' 
        dgvAlat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAlat.Location = New Point(59, 256)
        dgvAlat.Name = "dgvAlat"
        dgvAlat.RowHeadersWidth = 62
        dgvAlat.Size = New Size(908, 370)
        dgvAlat.TabIndex = 7
        ' 
        ' lblTotalDipinjam
        ' 
        lblTotalDipinjam.AutoSize = True
        lblTotalDipinjam.Location = New Point(855, 675)
        lblTotalDipinjam.Name = "lblTotalDipinjam"
        lblTotalDipinjam.Size = New Size(22, 25)
        lblTotalDipinjam.TabIndex = 8
        lblTotalDipinjam.Text = "0"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Black", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(883, 675)
        Label3.Name = "Label3"
        Label3.Size = New Size(50, 25)
        Label3.TabIndex = 9
        Label3.Text = "Unit"
        ' 
        ' errInput
        ' 
        errInput.ContainerControl = Me
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(59, 675)
        Label4.Name = "Label4"
        Label4.Size = New Size(205, 25)
        Label4.TabIndex = 10
        Label4.Text = "Total Unit Yang Dipinjam"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(59, 744)
        Label5.Name = "Label5"
        Label5.Size = New Size(458, 25)
        Label5.TabIndex = 11
        Label5.Text = "Stok Tersedia + Dipinjam Selalu Sama Dengan Stok Awal"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(59, 9)
        Label6.Name = "Label6"
        Label6.Size = New Size(488, 45)
        Label6.TabIndex = 12
        Label6.Text = "Peminjaman Alat Laboratorium"
        ' 
        ' FrmPeminjamanAlat
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1027, 890)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(lblTotalDipinjam)
        Controls.Add(dgvAlat)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnReset)
        Controls.Add(btnKembalikan)
        Controls.Add(btnPinjam)
        Controls.Add(txtJumlah)
        Controls.Add(cboAlat)
        Name = "FrmPeminjamanAlat"
        Text = "Peminjaman Alat Laboratorium"
        CType(dgvAlat, ComponentModel.ISupportInitialize).EndInit()
        CType(errInput, ComponentModel.ISupportInitialize).EndInit()
        CType(bsAlat, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cboAlat As ComboBox
    Friend WithEvents txtJumlah As TextBox
    Friend WithEvents btnPinjam As Button
    Friend WithEvents btnKembalikan As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents dgvAlat As DataGridView
    Friend WithEvents lblTotalDipinjam As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents errInput As ErrorProvider
    Friend WithEvents bsAlat As BindingSource
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
End Class