Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        End
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If Txtnama.Text = "admin" And Txtpassword.Text = "12345" Then
            MsgBox("Selamat Andan Berhasil Login", vbInformation)
            Form2.Show()
            Me.Hide()
        Else
            MsgBox("Username Dan Password Salah")
        End If
    End Sub
End Class
