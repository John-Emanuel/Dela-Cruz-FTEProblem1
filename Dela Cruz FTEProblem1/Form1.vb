Public Class Form1

    Dim titles As New List(Of String)
    Dim artists As New List(Of String)
    Dim categories As New List(Of String)
    Dim prices As New List(Of Decimal)

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        ' Check if inputs are complete
        If txtTitle.Text = "" Or txtArtist.Text = "" Or cmbCategory.Text = "" Then
            MessageBox.Show("Please fill in all fields.", "Warning")
            Exit Sub
        End If

        ' Add artwork details to lists
        titles.Add(txtTitle.Text)
        artists.Add(txtArtist.Text)
        categories.Add(cmbCategory.Text)
        prices.Add(numPrice.Value)

        ' Display in listbox
        lstArtworks.Items.Add(txtTitle.Text & " - " & txtArtist.Text & " (" & cmbCategory.Text & ") ₱" & numPrice.Value)

        ' Clear input fields
        txtTitle.Clear()
        txtArtist.Clear()
        cmbCategory.Text = ""
        numPrice.Value = 0
    End Sub

    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyze.Click
        If prices.Count = 0 Then
            MessageBox.Show("No artworks recorded.", "Info")
            Exit Sub
        End If

        ' Calculate details
        Dim total As Integer = prices.Count
        Dim average As Decimal = prices.Average()
        Dim highest As Decimal = prices.Max()
        Dim lowest As Decimal = prices.Min()
        Dim highestIndex As Integer = prices.IndexOf(highest)
        Dim lowestIndex As Integer = prices.IndexOf(lowest)

        ' Show results
        Dim result As String = ""
        result &= "Total Artworks: " & total & vbCrLf
        result &= "Average Price: ₱" & Math.Round(average, 2) & vbCrLf
        result &= "Highest Price: " & titles(highestIndex) & " by " & artists(highestIndex) & " (₱" & highest & ")" & vbCrLf
        result &= "Lowest Price: " & titles(lowestIndex) & " by " & artists(lowestIndex) & " (₱" & lowest & ")"

        MessageBox.Show(result, "Exhibit Summary")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        titles.Clear()
        artists.Clear()
        categories.Clear()
        prices.Clear()
        lstArtworks.Items.Clear()
        MessageBox.Show("All records cleared.", "Info")
    End Sub

End Class
