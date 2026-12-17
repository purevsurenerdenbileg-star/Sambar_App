Imports System.Windows.Forms
Imports System.Drawing
Imports System.IO

Public Class MainForm
    Inherits Form

    Private ReadOnly hurdan As New FlowLayoutPanel()

    Public Sub New()
        Me.Text = "Удирдлагын самбар"
        Me.FormBorderStyle = FormBorderStyle.None
        Me.WindowState = FormWindowState.Maximized
        Me.BackColor = Color.FromArgb(25, 35, 90)
        Me.KeyPreview = True

        Dim garchig As New Label With {
            .Text = "НУТГИЙН УДИРДЛАГЫН ОРДОН",
            .Dock = DockStyle.Top, .Height = 80,
            .Font = New Font("Segoe UI", 28, FontStyle.Bold),
            .ForeColor = Color.White, .TextAlign = ContentAlignment.MiddleCenter,
            .BackColor = Color.FromArgb(15, 22, 60)}

        Dim gear As New Label With {
            .Text = ChrW(&H2699), .Dock = DockStyle.Right, .Width = 70,
            .Font = New Font("Segoe UI Symbol", 22), .ForeColor = Color.FromArgb(90, 100, 150),
            .TextAlign = ContentAlignment.MiddleCenter, .Cursor = Cursors.Hand}
        AddHandler gear.Click, Sub(s As Object, e As EventArgs) Admin()
        garchig.Controls.Add(gear)

        hurdan.Dock = DockStyle.Fill
        hurdan.AutoScroll = True
        hurdan.Padding = New Padding(20)
        hurdan.FlowDirection = FlowDirection.LeftToRight
        hurdan.WrapContents = True

        Me.Controls.Add(hurdan)
        Me.Controls.Add(garchig)
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Sambar()
    End Sub

    Private Sub Sambar()
        hurdan.Controls.Clear()
        Dim ajiltnuud = Program.UnshiHuvaar()
        If ajiltnuud.Count = 0 Then
            MessageBox.Show("data\ajiltan.csv файл олдсонгүй.")
            Return
        End If
        Dim maxW = Me.ClientSize.Width - 70
        For Each buleg In ajiltnuud.GroupBy(Function(a) a.Hetes)
            Dim hetes As New FlowLayoutPanel With {
                .FlowDirection = FlowDirection.TopDown, .WrapContents = False,
                .AutoSize = True, .Margin = New Padding(10),
                .BackColor = Color.FromArgb(45, 70, 150), .Padding = New Padding(10)}
            hetes.Controls.Add(New Label With {
                .Text = buleg.Key.ToUpper(), .AutoSize = True,
                .Font = New Font("Segoe UI", 14, FontStyle.Bold),
                .ForeColor = Color.White, .Margin = New Padding(0, 0, 0, 8)})
            Dim dotor As New FlowLayoutPanel With {
                .AutoSize = True, .WrapContents = True,
                .MaximumSize = New Size(Math.Min(maxW, 5 * 140), 0)}
            For Each a In buleg
                dotor.Controls.Add(Kart(a))
            Next
            hetes.Controls.Add(dotor)
            hurdan.Controls.Add(hetes)
        Next
    End Sub

    Private Function Kart(a As Ajiltan) As Panel
        Dim p As New Panel With {.Width = 130, .Height = 190, .Margin = New Padding(5),
                                 .BackColor = Color.White, .Cursor = Cursors.Hand}
        Dim pb As New PictureBox With {
            .Dock = DockStyle.Top, .Height = 150, .SizeMode = PictureBoxSizeMode.Zoom,
            .Image = Program.ZuragAvah(a, 130, 150), .Cursor = Cursors.Hand}
        Dim lb As New Label With {
            .Text = a.Ner, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .BackColor = Color.FromArgb(230, 235, 250), .Cursor = Cursors.Hand}
        p.Controls.Add(lb)
        p.Controls.Add(pb)
        Dim sh As EventHandler = Sub(s, e) Delgerengui(a)
        AddHandler p.Click, sh
        AddHandler pb.Click, sh
        AddHandler lb.Click, sh
        Return p
    End Function

    Private Sub Delgerengui(a As Ajiltan)
        Using f As New DetailForm(a)
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub Admin()
        Dim n = Microsoft.VisualBasic.Interaction.InputBox("Админ нууц үгээ оруулна уу:", "Админ", "")
        If n = "" Then Return
        If n <> Program.NuutsUg Then
            MessageBox.Show("Нууц үг буруу байна.")
            Return
        End If
        Using f As New AdminForm()
            f.ShowDialog(Me)
        End Using
        Sambar()
    End Sub

    ' Ctrl+Q дарвал программаас гарна
    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.Control AndAlso e.KeyCode = Keys.Q Then Application.Exit()
        If e.Control AndAlso e.KeyCode = Keys.A Then Admin()
        MyBase.OnKeyDown(e)
    End Sub
End Class
