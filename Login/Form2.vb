Public Class Form2

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btncetak.Click
        MsgBox("Nama: " & Txtnama.Text & vbNewLine &
              "Kelas: " & ComboBoxkelas.Text & vbNewLine &
              "Nis: " & Txtnis.Text & vbNewLine &
              "Pembayaran ke: " & ComboBox1.Text & vbNewLine &
              "Jumlah Pembayaran: " & Txtjumlah.Text & vbNewLine &
              "Denda: " & Txtdenda.Text & vbNewLine &
              "Total biaya: " & Txttotal.Text & vbNewLine)
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Txtnama.Clear()
        Txtnis.Clear()
        Txtjumlah.Clear()
        Txtdenda.Clear()
        Txttotal.Clear()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
    Private Sub TextBox4_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Txtdenda.TextChanged
        Txttotal.Text = Val(Txtjumlah.Text) + Val(Txtdenda.Text)
    End Sub
End Class