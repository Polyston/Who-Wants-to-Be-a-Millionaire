Public Class LeaderboardOptions

    ' Handles the form loading
    Private Sub LeaderboardOptions_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Ensures form is painted in memory before being displayed to the user
        Me.DoubleBuffered = True

        ' Paints the form's background
        AddHandler Me.Paint, AddressOf Form_Paint

        LeaderboardOptionsUISetup()

        ' Paints the desired text onto the specified buttons
        ButtonText_Paint(btnResetLeaderboard, "Reset Leaderboard", Btn_Standardfontsize, Color.White, Nothing, True)
        ButtonText_Paint(btnLoadLeaderboard, "Load Leaderboard", Btn_Standardfontsize, Color.White, Nothing, True)
        ButtonText_Paint(btnSaveLeaderboard, "Save Leaderboard", Btn_Standardfontsize, Color.White, Nothing, True)
        ButtonText_Paint(btnReturn, "Return", Btn_Standardfontsize, Color.White, Nothing, True)
    End Sub





    ' Writes the data stored in the leaderboard to the CSV file being saved by the user
    Private Sub uploadLeaderboardDataToCSV(ByVal CSV_File As String, ByVal pd() As Player)

        ' Determines which row is currently having data inputted into it
        Dim counter = 0

        ' Opens the CSV file the user would like to save data to
        FileOpen(1, CSV_File, OpenMode.Output)

        ' Conditional loop writes data to the CSV file if the end of the leaderboard data array has not been reached... The counter is incremented with each iteration of the loop
        While counter < pd.Length - 1
            Print(1, pd(counter).Name & "," & pd(counter).moneyEarned & vbLf)
            counter += 1
        End While

        ' Closes the CSV file
        FileClose(1)

    End Sub





    ' Resets the leaderboard back to it's initial template
    Private Sub resetLeaderboardData(ByVal CSV_File As String)

        ' Sends a message box to the user signifying the leaderboard is updated
        MessageBox.Show("Leaderboard Updated", "File Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Completely Resets Leaderboard Form
        Leaderboard.Close()
        Leaderboard.Show()

        ' Retrieves data from the standard leaderboard CSV file and paints it in available slots
        getData(Players, CSV_File)
        sortData(Players)
        uploadDataToLeaderboard(Players, Leaderboard)

        ' Closes the form
        Me.Close()

    End Sub





    ' Loads leaderboards data from the selected CSV file into the leaderboard form
    Private Sub LoadLeaderboardData()

        ' Enables the user to select the CSV file of their choice
        Using ofd As New OpenFileDialog()

            ' Variables ensure that the user is in the directory where the CSV files are stored and that they only choose a CSV file
            ofd.InitialDirectory = initLeaderboardDir
            ofd.Filter = "CSV Files (*.csv)|*.csv"
            ofd.Title = "Load CSV Data"

            ' If the user has successfully selected a CSV file, the data is uploaded to the leaderboard form
            If ofd.ShowDialog() = DialogResult.OK Then

                ' Saves the csv filename to a variable and displays that the leaderboard has been updated to the user
                Dim LeaderboardData As String = ofd.FileName
                MessageBox.Show("Leaderboard Updated", "File Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Completely resets the leaderboard form
                Leaderboard.Close()
                Leaderboard.Show()

                ' Retrieves data from the file name stored in leaderboardData and paints it in available slots
                getData(Players, LeaderboardData)
                sortData(Players)
                uploadDataToLeaderboard(Players, Leaderboard)

                ' Closes the form
                Me.Close()

            End If
        End Using
    End Sub






    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to react to button clicks
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub btnResetLeaderboard_Click(sender As Object, e As EventArgs) Handles btnResetLeaderboard.Click

        ' Calls the resetLeaderboardData function to return leaderboard data to its original state
        resetLeaderboardData(standardLeaderboardCSVPath)
    End Sub

    Private Sub btnSaveLeaderboard_Click(sender As Object, e As EventArgs) Handles btnSaveLeaderboard.Click

        ' Stores the name of the CSV file which the user is saving
        CSV_Filename = InputBox("Please enter the name of the CSV file you are saving...", "Save CSV File")

        ' Calls the uploadLeaderboardDataToCSV function to upload leaderboard data to the saved CSV file
        If CSV_Filename <> "" Then
            uploadLeaderboardDataToCSV(System.IO.Path.Combine(DirPath, "Leaderboard_Data", CSV_Filename + ".csv"), Players)
        End If

    End Sub

    Private Sub btnLoadLeaderboard_Click(sender As Object, e As EventArgs) Handles btnLoadLeaderboard.Click

        ' Calls the LoadLeaderboardData function to replace leaderboard data with new data from a csv file
        LoadLeaderboardData()
    End Sub

    Private Sub btnReturn_Click(sender As Object, e As EventArgs) Handles btnReturn.Click

        ' Closes the form
        Close()
    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------





    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to change the appearance of buttons when hovered over and when the mouse leaves them
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub btnReturn_Enter(sender As Object, e As EventArgs) Handles btnReturn.MouseEnter
        Cursor = Cursors.Hand
        btnReturn.BackColor = Color.Orange
    End Sub

    Private Sub btnReturn_Leave(sender As Object, e As EventArgs) Handles btnReturn.MouseLeave
        Cursor = Cursors.Default
        btnReturn.BackColor = Color.Transparent
    End Sub

    Private Sub btnResetLeaderboard_Enter(sender As Object, e As EventArgs) Handles btnResetLeaderboard.MouseEnter
        Cursor = Cursors.Hand
        btnResetLeaderboard.BackColor = Color.Orange
    End Sub

    Private Sub btnResetLeaderboard_Leave(sender As Object, e As EventArgs) Handles btnResetLeaderboard.MouseLeave
        Cursor = Cursors.Default
        btnResetLeaderboard.BackColor = Color.Transparent
    End Sub

    Private Sub btnSaveLeaderboard_Enter(sender As Object, e As EventArgs) Handles btnSaveLeaderboard.MouseEnter
        Cursor = Cursors.Hand
        btnSaveLeaderboard.BackColor = Color.Orange
    End Sub

    Private Sub btnSaveLeaderboard_Leave(sender As Object, e As EventArgs) Handles btnSaveLeaderboard.MouseLeave
        Cursor = Cursors.Default
        btnSaveLeaderboard.BackColor = Color.Transparent
    End Sub

    Private Sub btnLoadLeaderboard_Enter(sender As Object, e As EventArgs) Handles btnLoadLeaderboard.MouseEnter
        Cursor = Cursors.Hand
        btnLoadLeaderboard.BackColor = Color.Orange
    End Sub

    Private Sub btnLoadLeaderboard_Leave(sender As Object, e As EventArgs) Handles btnLoadLeaderboard.MouseLeave
        Cursor = Cursors.Default
        btnLoadLeaderboard.BackColor = Color.Transparent
    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    Sub LeaderboardOptionsUISetup()
    End Sub

End Class