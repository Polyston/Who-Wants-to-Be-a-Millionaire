Public Class Finish




    ' Handles the form loading
    Private Sub Finish_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Ensures form is painted in memory before being displayed to the user
        Me.DoubleBuffered = True

        ' Paints the form's background
        AddHandler Me.Paint, AddressOf Form_Paint

        FinishUISetup()

        'Additional precautions to ensure designer has no images preloaded to objects prior to the application running
        PictureBox1.Image = logo

        btnRetry.Image = btn_Standard
        btnLeaderboard.Image = btn_Standard
        btnReturnToMenu.Image = btn_Standard

        ' Ensures that as text changes, it is centred horizontally within the form
        lblFinish.Location = New Point((Me.Width / 2) - (lblFinish.Width / 2), lblFinish.Location.Y)
        lblMoneyEarned.Location = New Point((Me.Width / 2) - (lblMoneyEarned.Width / 2), lblMoneyEarned.Location.Y)



        ' Paints the desired text onto the specified buttons
        ButtonText_Paint(btnRetry, "Retry", Btn_Standardfontsize, Color.White, btn_Standard)
        ButtonText_Paint(btnLeaderboard, "Leaderboard", Btn_Standardfontsize, Color.White, btn_Standard)
        ButtonText_Paint(btnReturnToMenu, "Return To Menu", Btn_Standardfontsize, Color.White, btn_Standard)
    End Sub






    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to react to button clicks
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub btnRetry_Click(sender As Object, e As EventArgs) Handles btnRetry.Click

        levelOfMoney = 0
        moneyEarned = 0

        ' Closes the form and the Game form is displayed to the user
        Close()
        Game.Show()
    End Sub

    Private Sub btnLeaderboard_Click(sender As Object, e As EventArgs) Handles btnLeaderboard.Click
        ' Leaderboard form is displayed to the user
        Leaderboard.Show()
    End Sub

    Private Sub btnReturnToMenu_Click(sender As Object, e As EventArgs) Handles btnReturnToMenu.Click
        ' Closes the form and the Start form is displayed to the user
        Close()
        Start.Show()
    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------





    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to change the appearance of buttons when hovered over and when the mouse leaves them
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub btnRetry_Enter(sender As Object, e As EventArgs) Handles btnRetry.MouseEnter
        Cursor = Cursors.Hand
        ButtonText_Paint(btnRetry, "Retry", Btn_Standardfontsize, Color.White, btn_Selected)
    End Sub
    Private Sub btnRetry_Leave(sender As Object, e As EventArgs) Handles btnRetry.MouseLeave
        Cursor = Cursors.Default
        ButtonText_Paint(btnRetry, "Retry", Btn_Standardfontsize, Color.White, btn_Standard)
    End Sub

    Private Sub btnLeaderboard_Enter(sender As Object, e As EventArgs) Handles btnLeaderboard.MouseEnter
        Cursor = Cursors.Hand
        ButtonText_Paint(btnLeaderboard, "Leaderboard", Btn_Standardfontsize, Color.White, btn_Selected)
    End Sub
    Private Sub btnLeaderboard_Leave(sender As Object, e As EventArgs) Handles btnLeaderboard.MouseLeave
        Cursor = Cursors.Default
        ButtonText_Paint(btnLeaderboard, "Leaderboard", Btn_Standardfontsize, Color.White, btn_Standard)
    End Sub

    Private Sub btnReturnToMenu_Enter(sender As Object, e As EventArgs) Handles btnReturnToMenu.MouseEnter
        Cursor = Cursors.Hand
        ButtonText_Paint(btnReturnToMenu, "Return To Menu", Btn_Standardfontsize, Color.White, btn_Selected)
    End Sub
    Private Sub btnReturnToMenu_Leave(sender As Object, e As EventArgs) Handles btnReturnToMenu.MouseLeave
        Cursor = Cursors.Default
        ButtonText_Paint(btnReturnToMenu, "Return To Menu", Btn_Standardfontsize, Color.White, btn_Standard)
    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    Sub FinishUISetup()
    End Sub
End Class