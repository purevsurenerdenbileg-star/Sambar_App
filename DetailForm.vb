Imports System.Windows.Forms
Imports System.Drawing
Imports System.IO
Imports System.Media

Public Class DetailForm
    Inherits Form

    Private player As SoundPlayer

    Public Sub New(a As Ajiltan)
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Size = New Size(900, 560)
        Me.BackColor = Color.White
        Me.Padding = New Padding(3)

        Dim pb As New PictureBox With {
            .Location = New Point(30, 30), .Size = New Size(260, 330),
            .SizeMode = PictureBoxSizeMode.Zoom, .Image = Program.ZuragAvah(a, 260, 330)}

        Dim ner As New Label With {
            .Text = a.Ner, .Location = New Point(320, 30), .AutoSize = True,
            .Font = New Font("Segoe UI", 22, FontStyle.Bold), .ForeColor = Color.FromArgb(25, 35, 90)}
        Dim tushaal As New Label With {
            .Text = a.Tushaal, .Location = New Point(320, 85), .Size = New Size(540, 60),
            .Font = New Font("Segoe UI", 13)}
        Dim holboo As New Label With {
            .Text = "Утас: " & a.Utas & vbCrLf & "Имэйл: " & a.Imeil,
            .Location = New Point(320, 150), .Size = New Size(540, 60),
            .Font = New Font("Segoe UI", 12)}

        Dim medeelel As New Label With {
            .Text = "Төгссөн сургууль:" & vbCrLf & a.Bolovsrol & vbCrLf & vbCrLf &
                    "Ажлын туршлага:" & vbCrLf & a.Turshlaga,
            .Location = New Point(30, 380), .Size = New Size(830, 100),
            .Font = New Font("Segoe UI", 11)}

        Dim hahah As New Button With {
            .Text = "Хаах", .Size = New Size(120, 40), .Location = New Point(740, 495),
            .BackColor = Color.FromArgb(25, 35, 90), .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
        AddHandler hahah.Click, Sub(s As Object, e As EventArgs) Me.Close()

        Me.Controls.AddRange(New Control() {pb, ner, tushaal, holboo, medeelel, hahah})

        Dim duuZam = Path.Combine(Application.StartupPath, "data", "duu", a.Duu)
        If a.Duu <> "" AndAlso File.Exists(duuZam) Then
            Dim tov As New Button With {
                .Text = "▶ Дуут танилцуулга", .Size = New Size(220, 40), .Location = New Point(320, 230),
                .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(230, 235, 250)}
            AddHandler tov.Click, Sub(s As Object, e As EventArgs)
                                      Try
                                          player = New SoundPlayer(duuZam)
                                          player.Play()
                                      Catch
                                          MessageBox.Show("Дууг тоглуулж чадсангүй (.wav байх ёстой).")
                                      End Try
                                  End Sub
            Me.Controls.Add(tov)
        End If
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        e.Graphics.DrawRectangle(New Pen(Color.FromArgb(25, 35, 90), 3), 1, 1, Me.Width - 3, Me.Height - 3)
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        If player IsNot Nothing Then player.Stop()
        MyBase.OnFormClosed(e)
    End Sub
End Class
