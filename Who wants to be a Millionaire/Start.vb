Imports System.Drawing

Public Class Start

    


    ' Handles the form loading
    Private Sub Start_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Ensures form is painted in memory before being displayed to the user
        Me.DoubleBuffered = True

        ' Paints the form's background
        AddHandler Me.Paint, AddressOf Form_Paint

        'Additional precautions to ensure designer has no images preloaded to objects prior to the application running
        imgMillionaireLogo.Image = GlobalVars.logo
        btnStart.Image = GlobalVars.btn_Standard
        btnHowToPlay.Image = GlobalVars.btn_Standard
        btnExit.Image = GlobalVars.btn_Standard

        btnStartConnection1.Image = GlobalVars.btnConnector
        btnStartConnection2.Image = GlobalVars.btnConnector

        btnHowToPlayConnection1.Image = GlobalVars.btnConnector
        btnHowToPlayConnection2.Image = GlobalVars.btnConnector

        btnExitConnection1.Image = GlobalVars.btnConnector
        btnExitConnection2.Image = GlobalVars.btnConnector

        ' Paints the desired text onto the specified buttons
        ButtonText_Paint(btnStart, "Start", Btn_Standardfontsize, Color.White, btn_Standard)
        ButtonText_Paint(btnHowToPlay, "How To Play", Btn_Standardfontsize, Color.White, btn_Standard)
        ButtonText_Paint(btnExit, "Exit", Btn_Standardfontsize, Color.White, btn_Standard)

        ' The theme song of the game show plays in the background while the user selects a button to press
        My.Computer.Audio.Play(ProgramStartAudio, AudioPlayMode.Background)


        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Start"
        Me.Text = "Start"



    End Sub






    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to react to button clicks
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click

        ' Stores the username provided by the user
        Username = InputBox("Please enter your username", "Confirm")

        ' Conditional loop validates user input and ensures it is between 1 and 25 characters
        While Username.Length > 25 Or Username.Length < 1
            If Username.Length < 1 Then
                Username = InputBox("Username must be at least 1 character long", "Confirm")
            ElseIf Username.Length > 25 Then
                Username = InputBox("Username must not exceed 25 characters in length", "Confirm")
            End If
        End While

        ' When the username is validated, the form is closed and the Game form is displayed to the user
        Hide()
        Game.Show()

    End Sub


    Private Sub btnHowToPlay_Click(sender As Object, e As EventArgs) Handles btnHowToPlay.Click

        ' Closes the form and the HowToPlay form is displayed to the user
        Me.Hide()
        HowToPlay.Show()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        ' Terminates the program
        End

    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------






    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to change the appearance of buttons when hovered over and when the mouse leaves them
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub btnStart_Enter(sender As Object, e As EventArgs) Handles btnStart.MouseEnter
        Cursor = Cursors.Hand
        ButtonText_Paint(btnStart, "Start", Btn_Standardfontsize, Color.White, btn_Selected)
    End Sub

    Private Sub btnStart_Leave(sender As Object, e As EventArgs) Handles btnStart.MouseLeave
        Cursor = Cursors.Default
        ButtonText_Paint(btnStart, "Start", Btn_Standardfontsize, Color.White, btn_Standard)
    End Sub

    Private Sub btnHowToPlay_Enter(sender As Object, e As EventArgs) Handles btnHowToPlay.MouseEnter
        Cursor = Cursors.Hand
        ButtonText_Paint(btnHowToPlay, "How To Play", Btn_Standardfontsize, Color.White, btn_Selected)
    End Sub

    Private Sub btnHowToPlay_Leave(sender As Object, e As EventArgs) Handles btnHowToPlay.MouseLeave
        Cursor = Cursors.Default
        ButtonText_Paint(btnHowToPlay, "How To Play", Btn_Standardfontsize, Color.White, btn_Standard)
    End Sub

    Private Sub btnExit_Enter(sender As Object, e As EventArgs) Handles btnExit.MouseEnter
        Cursor = Cursors.Hand
        ButtonText_Paint(btnExit, "Exit", Btn_Standardfontsize, Color.White, btn_Selected)
    End Sub

    Private Sub btnExit_Leave(sender As Object, e As EventArgs) Handles btnExit.MouseLeave
        Cursor = Cursors.Default
        ButtonText_Paint(btnExit, "Exit", Btn_Standardfontsize, Color.White, btn_Standard)
    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

End Class
