Imports System.Windows.Forms
Imports System.Drawing
Imports System.IO
Imports System.Text

Public Class Ajiltan
    Public Property Hetes As String
    Public Property Ner As String
    Public Property Tushaal As String
    Public Property Utas As String
    Public Property Imeil As String
    Public Property Bolovsrol As String
    Public Property Turshlaga As String
    Public Property Zurag As String
    Public Property Duu As String
End Class

Public Module Program
    ' Админ нууц үг. Хүссэнээрээ солиорой.
    Public Const NuutsUg As String = "1234"

    Public Function Tseverle(s As String) As String
        If s Is Nothing Then Return ""
        Return s.Replace(";", ",").Replace(vbCr, " ").Replace(vbLf, " ").Trim()
    End Function

    Public Sub Hadgalah(jagsaalt As List(Of Ajiltan))
        Dim zam = Path.Combine(Application.StartupPath, "data", "ajiltan.csv")
        Dim sb As New StringBuilder()
        sb.AppendLine("Хэлтэс;Нэр;Албан тушаал;Утас;Имэйл;Боловсрол;Туршлага;Зураг;Дуу")
        For Each a In jagsaalt
            sb.AppendLine(String.Join(";", New String() {a.Hetes, a.Ner, a.Tushaal, a.Utas, a.Imeil, a.Bolovsrol, a.Turshlaga, a.Zurag, a.Duu}))
        Next
        File.WriteAllText(zam, sb.ToString(), New UTF8Encoding(True))
    End Sub
    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New MainForm())
    End Sub

    Public Function UnshiHuvaar() As List(Of Ajiltan)
        Dim jagsaalt As New List(Of Ajiltan)
        Dim zam = Path.Combine(Application.StartupPath, "data", "ajiltan.csv")
        If Not File.Exists(zam) Then Return jagsaalt
        For Each mur In File.ReadAllLines(zam, Encoding.UTF8).Skip(1)
            If String.IsNullOrWhiteSpace(mur) Then Continue For
            Dim t = mur.Split(";"c)
            ReDim Preserve t(8)
            For i = 0 To 8
                If t(i) Is Nothing Then t(i) = ""
                t(i) = t(i).Trim()
            Next
            jagsaalt.Add(New Ajiltan With {
                .Hetes = t(0), .Ner = t(1), .Tushaal = t(2), .Utas = t(3),
                .Imeil = t(4), .Bolovsrol = t(5), .Turshlaga = t(6),
                .Zurag = t(7), .Duu = t(8)})
        Next
        Return jagsaalt
    End Function

    Public Function ZuragAvah(a As Ajiltan, w As Integer, h As Integer) As Image
        Dim zam = Path.Combine(Application.StartupPath, "data", "zurag", a.Zurag)
        Try
            If a.Zurag <> "" AndAlso File.Exists(zam) Then
                Using src As New Bitmap(zam)
                    Return New Bitmap(src)
                End Using
            End If
        Catch
        End Try
        ' Зураг олдохгүй бол эхний үсэгтэй хоосон дүрс зурна
        Dim bmp As New Bitmap(w, h)
        Using g = Graphics.FromImage(bmp)
            g.Clear(Color.FromArgb(120, 140, 175))
            Dim idx = a.Ner.IndexOf("."c)
            Dim useg As String = "?"
            If a.Ner.Length > 0 Then useg = a.Ner.Substring(Math.Min(idx + 1, a.Ner.Length - 1), 1)
            Using f As New Font("Segoe UI", h \ 3, FontStyle.Bold)
                Dim sz = g.MeasureString(useg, f)
                g.DrawString(useg, f, Brushes.White, (w - sz.Width) / 2, (h - sz.Height) / 2)
            End Using
        End Using
        Return bmp
    End Function
End Module
