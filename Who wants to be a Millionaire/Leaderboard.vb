Imports System.Drawing.Text

Public Class Leaderboard


    ' Handles the form loading
    Private Sub Leaderboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Ensures form is painted in memory before being displayed to the user
        Me.DoubleBuffered = True

        ' Paints the form's background
        AddHandler Me.Paint, AddressOf Form_Paint

        LeaderboardUISetup()

        'Additional precautions to ensure designer has no images preloaded to objects prior to the application running
        btnLeaderboardReturn.Image = btn_Standard
        btnLeaderboardOptions.Image = btn_Standard

        ' Paints the desired text onto the specified buttons
        ButtonText_Paint(btnLeaderboardReturn, "Return", Btn_Standardfontsize, Color.White, btn_Standard)
        ButtonText_Paint(btnLeaderboardOptions, "Options", Btn_Standardfontsize, Color.White, btn_Standard)

        If cancelLeaderboardStandardLoad = False Then

            ' Data from the provided filepath is uploaded to the Players array of records and sorted appropriately
            getData(Players, standardLeaderboardCSVPath)
            sortData(Players)
            cancelLeaderboardStandardLoad = True

        End If

        ' If the money earned by the player throughout the entirety of their gameplay is greater than the lowest score, the lowest score is removed from the Player array of records and player data is added 
        If moneyEarned >= Players(Players.Length - 1).moneyEarned Then
            Players(Players.Length - 1).Name = Username
            Players(Players.Length - 1).moneyEarned = moneyEarned

            sortData(Players)
        End If

        ' Data is sorted again, which accounts for added player data, and then painted into leaderboard cells in the form
        uploadDataToLeaderboard(Players, Me)


    End Sub

    ' Removes the lowest score in the Players array of records
    Private Sub removeLowestScore(ByRef pd() As Player)
        pd(pd.Length - 1).Name = ""
        pd(pd.Length - 1).moneyEarned = 0
    End Sub


    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to react to button clicks
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub btnLeaderboardReturn_Click(sender As Object, e As EventArgs) Handles btnLeaderboardReturn.Click

        ' Closes both the current form and the leaderboardOptions form if it is open
        Me.Close()
        LeaderboardOptions.Close()

    End Sub

    Private Sub btnLeaderboardOptions_Click(sender As Object, e As EventArgs) Handles btnLeaderboardOptions.Click

        ' The LeaderboardOptions form is displayed to the user
        LeaderboardOptions.Show()

    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------





    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to change the appearance of buttons when hovered over and when the mouse leaves them
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub btnLeaderboardReturn_Enter(sender As Object, e As EventArgs) Handles btnLeaderboardReturn.MouseEnter
        Cursor = Cursors.Hand
        ButtonText_Paint(btnLeaderboardReturn, "Return", Btn_Standardfontsize, Color.White, btn_Selected)
    End Sub
    Private Sub btnLeaderboardReturn_Leave(sender As Object, e As EventArgs) Handles btnLeaderboardReturn.MouseLeave
        Cursor = Cursors.Default
        ButtonText_Paint(btnLeaderboardReturn, "Return", Btn_Standardfontsize, Color.White, btn_Standard)
    End Sub

    Private Sub btnLeaderboardOptions_Enter(sender As Object, e As EventArgs) Handles btnLeaderboardOptions.MouseEnter
        Cursor = Cursors.Hand
        ButtonText_Paint(btnLeaderboardOptions, "Options", Btn_Standardfontsize, Color.White, btn_Selected)
    End Sub

    Private Sub btnLeaderboardOptions_Leave(sender As Object, e As EventArgs) Handles btnLeaderboardOptions.MouseLeave
        Cursor = Cursors.Default
        ButtonText_Paint(btnLeaderboardOptions, "Options", Btn_Standardfontsize, Color.White, btn_Standard)
    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    Sub LeaderboardUISetup()


    End Sub

End Class