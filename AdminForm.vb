Imports System.Windows.Forms
Imports System.Drawing
Imports System.IO

Public Class AdminForm
    Inherits Form

    Private jagsaalt As List(Of Ajiltan)
    Private songogdson As Ajiltan = Nothing

    Private lv As New ListView()
    Private cbHetes As New ComboBox()
    Private tbNer As New TextBox()
    Private tbTushaal As New TextBox()
    Private tbUtas As New TextBox()
    Private tbImeil As New TextBox()
    Private tbBolovsrol As New TextBox()
    Private tbTurshlaga As New TextBox()
    Private tbZurag As New TextBox()
    Private tbDuu As New TextBox()
    Private pb As New PictureBox()

    Public Sub New()
        Me.Text = "Админ удирдлага"
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.ClientSize = New Size(1100, 500)

        jagsaalt = Program.UnshiHuvaar()

        lv.Location = New Point(15, 15)
        lv.Size = New Size(300, 470)
        lv.View = View.Details
        lv.FullRowSelect = True
        lv.HideSelection = False
        lv.MultiSelect = False
        lv.Columns.Add("Хэлтэс", 120)
        lv.Columns.Add("Нэр", 160)
        AddHandler lv.SelectedIndexChanged, AddressOf Songoh
        Me.Controls.Add(lv)

        cbHetes.DropDownStyle = ComboBoxStyle.DropDown
        Mor("Хэлтэс:", cbHetes, 20)
        Mor("Нэр:", tbNer, 60)
        Mor("Албан тушаал:", tbTushaal, 100)
        Mor("Утас:", tbUtas, 140)
        Mor("Имэйл:", tbImeil, 180)
        Mor("Төгссөн сургууль:", tbBolovsrol, 220)
        Mor("Ажлын туршлага:", tbTurshlaga, 260)
        Mor("Зураг (файл):", tbZurag, 300)
        Mor("Дуу (.wav):", tbDuu, 340)
        tbZurag.Width = 310
        tbDuu.Width = 310
        tbZurag.ReadOnly = True
        tbDuu.ReadOnly = True
        Me.Controls.Add(Tovch("Сонгох", 780, 299, 100, AddressOf ZuragSongoh))
        Me.Controls.Add(Tovch("Сонгох", 780, 339, 100, AddressOf DuuSongoh))

        pb.Location = New Point(900, 20)
        pb.Size = New Size(170, 220)
        pb.SizeMode = PictureBoxSizeMode.Zoom
        pb.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(pb)

        Me.Controls.Add(Tovch("Шинэ ажилтан", 330, 400, 130, AddressOf Shine))
        Me.Controls.Add(Tovch("Хадгалах", 470, 400, 130, AddressOf Hadgalah))
        Me.Controls.Add(Tovch("Устгах", 610, 400, 130, AddressOf Ustgah))
        Me.Controls.Add(Tovch("Хаах", 750, 400, 130, AddressOf Haah))

        Me.Controls.Add(New Label With {
            .Text = "Шинэ хэлтэс нэмэхийн тулд хэлтсийн нэрийг шууд бичнэ.",
            .Location = New Point(330, 455), .AutoSize = True, .ForeColor = Color.Gray})

        Shinechleh()
    End Sub

    Private Sub Mor(text As String, c As Control, y As Integer)
        Me.Controls.Add(New Label With {.Text = text, .Location = New Point(330, y + 4), .AutoSize = True})
        c.Location = New Point(460, y)
        c.Width = 420
        Me.Controls.Add(c)
    End Sub

    Private Function Tovch(text As String, x As Integer, y As Integer, w As Integer, h As EventHandler) As Button
        Dim b As New Button With {.Text = text, .Location = New Point(x, y), .Size = New Size(w, 36)}
        AddHandler b.Click, h
        Return b
    End Function

    Private Sub Shinechleh()
        lv.Items.Clear()
        For Each a In jagsaalt.OrderBy(Function(x) x.Hetes)
            Dim it As New ListViewItem(New String() {a.Hetes, a.Ner})
            it.Tag = a
            lv.Items.Add(it)
        Next
        cbHetes.Items.Clear()
        For Each h In jagsaalt.Select(Function(x) x.Hetes).Distinct()
            cbHetes.Items.Add(h)
        Next
    End Sub

    Private Sub Songoh(sender As Object, e As EventArgs)
        If lv.SelectedItems.Count = 0 Then Return
        Dim a = CType(lv.SelectedItems(0).Tag, Ajiltan)
        songogdson = a
        cbHetes.Text = a.Hetes
        tbNer.Text = a.Ner
        tbTushaal.Text = a.Tushaal
        tbUtas.Text = a.Utas
        tbImeil.Text = a.Imeil
        tbBolovsrol.Text = a.Bolovsrol
        tbTurshlaga.Text = a.Turshlaga
        tbZurag.Text = a.Zurag
        tbDuu.Text = a.Duu
        pb.Image = Program.ZuragAvah(a, 170, 220)
    End Sub

    Private Sub Shine(sender As Object, e As EventArgs)
        lv.SelectedItems.Clear()
        songogdson = Nothing
        cbHetes.Text = ""
        tbNer.Text = ""
        tbTushaal.Text = ""
        tbUtas.Text = ""
        tbImeil.Text = ""
        tbBolovsrol.Text = ""
        tbTurshlaga.Text = ""
        tbZurag.Text = ""
        tbDuu.Text = ""
        pb.Image = Nothing
        cbHetes.Focus()
    End Sub

    Private Sub Hadgalah(sender As Object, e As EventArgs)
        If Program.Tseverle(cbHetes.Text) = "" OrElse Program.Tseverle(tbNer.Text) = "" Then
            MessageBox.Show("Хэлтэс болон Нэр заавал бөглөгдөнө.")
            Return
        End If
        If songogdson Is Nothing Then
            songogdson = New Ajiltan()
            jagsaalt.Add(songogdson)
        End If
        With songogdson
            .Hetes = Program.Tseverle(cbHetes.Text)
            .Ner = Program.Tseverle(tbNer.Text)
            .Tushaal = Program.Tseverle(tbTushaal.Text)
            .Utas = Program.Tseverle(tbUtas.Text)
            .Imeil = Program.Tseverle(tbImeil.Text)
            .Bolovsrol = Program.Tseverle(tbBolovsrol.Text)
            .Turshlaga = Program.Tseverle(tbTurshlaga.Text)
            .Zurag = Program.Tseverle(tbZurag.Text)
            .Duu = Program.Tseverle(tbDuu.Text)
        End With
        Program.Hadgalah(jagsaalt)
        Shinechleh()
        For Each it As ListViewItem In lv.Items
            If it.Tag Is songogdson Then it.Selected = True
        Next
        MessageBox.Show("Хадгаллаа.")
    End Sub

    Private Sub Ustgah(sender As Object, e As EventArgs)
        If songogdson Is Nothing Then Return
        If MessageBox.Show(songogdson.Ner & " -г устгах уу?", "Баталгаажуулах",
                           MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        jagsaalt.Remove(songogdson)
        Program.Hadgalah(jagsaalt)
        Shinechleh()
        Shine(Nothing, EventArgs.Empty)
    End Sub

    Private Sub ZuragSongoh(sender As Object, e As EventArgs)
        Using d As New OpenFileDialog With {.Filter = "Зураг|*.jpg;*.jpeg;*.png;*.bmp"}
            If d.ShowDialog() <> DialogResult.OK Then Return
            tbZurag.Text = Huulah(d.FileName, "zurag")
            pb.Image = Program.ZuragAvah(New Ajiltan With {.Ner = tbNer.Text, .Zurag = tbZurag.Text}, 170, 220)
        End Using
    End Sub

    Private Sub DuuSongoh(sender As Object, e As EventArgs)
        Using d As New OpenFileDialog With {.Filter = "Дуу (.wav)|*.wav"}
            If d.ShowDialog() <> DialogResult.OK Then Return
            tbDuu.Text = Huulah(d.FileName, "duu")
        End Using
    End Sub

    ' Сонгосон файлыг data\zurag эсвэл data\duu хавтсанд хуулж, зөвхөн нэрийг буцаана
    Private Function Huulah(eh As String, havtas As String) As String
        Dim dir = Path.Combine(Application.StartupPath, "data", havtas)
        Directory.CreateDirectory(dir)
        Dim zorilt = Path.Combine(dir, Path.GetFileName(eh))
        If Not String.Equals(Path.GetFullPath(eh), Path.GetFullPath(zorilt), StringComparison.OrdinalIgnoreCase) Then
            File.Copy(eh, zorilt, True)
        End If
        Return Path.GetFileName(eh)
    End Function

    Private Sub Haah(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
End Class
