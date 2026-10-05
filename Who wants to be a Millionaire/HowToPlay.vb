Public Class HowToPlay

    ' Controls the page the user is on
    Dim NavigationTracker As Integer = 0
    Dim NavigationMaximum As Integer = 12

    ' Controls both navigation arrows
    Dim minimumWidth As Integer = 167
    Dim WidthIncreaseLimit As Integer = 50
    Dim targetWidth As Integer = minimumWidth + WidthIncreaseLimit

    ' Controls the forward navigation arrow
    Dim NavigationAnimationF_Forward_Abort As Boolean = False
    Dim NavigationAnimationF_Backward_Abort As Boolean = False

    ' Controls the backwards navigation arrow
    Dim NavigationAnimationB_Forward_Abort As Boolean = False
    Dim NavigationAnimationB_Backward_Abort As Boolean = False

    ' Text is stored for each navigation page =
    Dim TextArea1 = "Thank you for executing my program! As a player within the Who Wants to Be a Millionaire trivia show, the overarching premise of the game is to correctly answer all questions and claim the monumental prize of £1000000. This is not an easy feat and will require you to use the lifelines you are provided with wisely and have your wits about you!"
    Dim lblTitle2_1 = "Start Of Program"
    Dim TextArea2_1 = "Initially, when you execute the program, you will be greeted by the main menu. From here, you will have three options, you can begin a round of Who Wants to Be a Millionaire by pressing the 'Start' button, you can enter this section by pressing the 'How to Play' button which introduces you to the variety of features within this program, or you can leave this program by pressing the 'Exit' button."

    Dim lblTitle2_2 = "Enter Your Username"
    Dim TextArea2_2 = "If you chose to press the 'Start' Button, you will be prompted to enter your username, this will be used to assign your score to your name within the leaderboard! "

    Dim lblTitle2_3 = "Start Of Game"
    Dim TextArea2_3 = "After entering your username, you will be taken to the game and assigned a randomly selected question with four corresponding answers, three of which are incorrect, and one that is correct. You are also provided with three lifelines which can only be used once throughout the entirety of the game."

    Dim lblTitle2_4 = "Answer Selected"
    Dim TextArea2_4 = "Upon selecting one of the available answers, you will be prompted to confirm your answer, if you choose not to confirm it, you will once again have to select one of the answers provided to you, if you choose to confirm it, it will flash green if you have chosen correctly, or flash red if it is incorrect."

    Dim lblTitle2_5 = "Correct Answer"
    Dim TextArea2_5 = "If the answer you selected was correct, this screen will be shown to you which will display the amount of money you have won so far and it will prompt you to continue to the next question or walk away with the money you have won."

    Dim lblTitle2_6 = "View Level Of Money"
    Dim TextArea2_6 = "While answering a question, you may also press the slider button on the right side of your screen to view the amount of money you have earned thus far and decide whether you want to walk away from the game or not. Furthermore, there are also three safety nets, £1000, £32000, and £1 Million where that is the amount of money you will leave with if you get a question wrong (or if you answer all 15 questions)."

    Dim lblTitle2_7 = "Lifeline: 50-50"
    Dim TextArea2_7 = "One of the three lifelines available to you is the 50-50 lifeline which will remove two incorrect answers from the four available answers, leaving you with one correct and one incorrect answer to choose from."

    Dim lblTitle2_8 = "Lifeline: Audience Graph"
    Dim TextArea2_8 = "Another lifeline available to you from the three lifelines is the Audience Graph lifeline which will call the 'Audience' to vote what they think is the correct answer. Please note answers past £1000 may be incorrect with increasing uncertainty."

    Dim lblTitle2_9 = "Lifeline: Phone"
    Dim TextArea2_9 = "The final lifeline available to you from the three lifelines is the Phone lifeline which will call 'Martin Lotarewicz', there are no other options to choose from, and answers provided by him may be incorrect with increasing uncertainty as you progress through the questions."

    Dim lblTitle2_10 = "Game Finish"
    Dim TextArea2_10 = "After selecting an incorrect answer or answering all 15 questions, you will be taken to the finish screen. From here, you will have three options, you can retry the game where you will start from scratch by pressing the 'Retry' button, you can view the leaderboard by pressing the 'Leaderboard' button, or you can return back to the main menu by pressing the 'Return to Menu' button."

    Dim lblTitle2_11 = "Leaderboard"
    Dim TextArea2_11 = "If you chose to press the 'Leaderboard' button, you will be presented with a list of all the previous winners in the game and if you have surpassed £1000, your name will also be displayed on the leaderboard alongside the money you achieved during the game. You will also be able to return to the 'Finish' screen if you press the 'Return' button, or view the options you can choose from for the leaderboard by pressing the 'Options' button."

    Dim lblTitle2_12 = "View the Leaderboard Options"
    Dim TextArea2_12 = "If you chose to press the 'Options' button, you now have four options presented to you, you can reset the leaderboard, which will return the list to its standard values. If you chose to save the leaderboard, you must carefully name the leaderboard within the folder you have been taken to to ensure it can be loaded later. If you choose to load a leaderboard, you can select any leaderboard you have saved thus far. If you chose to return, you will be taken back to the leaderboard screen."



    ' Handles the form loading
    Private Sub HowToPlay_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Ensures form is painted in memory before being displayed to the user
        Me.DoubleBuffered = True

        ' Paints the form's background
        AddHandler Me.Paint, AddressOf Form_Paint

        HowToPlayUISetup()

        'Additional precautions to ensure designer has no images preloaded to objects prior to the application running
        PicGuide.Image = Start_Guide
        navigateBackwards.Image = btn_Navigate
        navigateForwards.Image = btn_Navigate

        lblTitle.Text = "Who Wants to Be a Millionaire"
        lblTextArea1.Text = TextArea1
        lblTitle2.Text = lblTitle2_1
        lblTextArea2.Text = TextArea2_1

        ' Creates a copy of the image and rotates the navigation arrow
        navigateBackwards.Image = CType(btn_Navigate.Clone(), Image)
        navigateBackwards.Image.RotateFlip(RotateFlipType.RotateNoneFlipX)

        navigateForwards.Image = CType(btn_Navigate.Clone(), Image)

    End Sub






    ' Shows the next page to the user in the form
    Private Sub navigateForwards_Click(sender As Object, e As EventArgs) Handles navigateForwards.Click

        ' Tracks the page the user is viewing
        NavigationTracker += 1

        ' Condition ensures that the forward navigation cannot function if the user is on the final page
        If NavigationTracker <> NavigationMaximum Then


            ' Select case statement assigns values to each object when the user enters a new page
            Select Case NavigationTracker
                Case 1
                    lblTextArea1.Text = TextArea1
                    lblTitle2.Text = lblTitle2_2
                    lblTextArea2.Text = TextArea2_2
                    PicGuide.Image = Start_EnterUsername_Guide
                Case 2
                    lblTextArea1.Text = TextArea1
                    lblTitle2.Text = lblTitle2_3
                    lblTextArea2.Text = TextArea2_3
                    PicGuide.Image = Game_Guide
                Case 3
                    lblTextArea1.Text = TextArea1
                    lblTitle2.Text = lblTitle2_4
                    lblTextArea2.Text = TextArea2_4
                    PicGuide.Image = Game_SelectAnswer_Guide
                Case 4
                    lblTextArea1.Text = TextArea1
                    lblTitle2.Text = lblTitle2_5
                    lblTextArea2.Text = TextArea2_5
                    PicGuide.Image = Game_CorrectAnswer_Guide
                Case 5
                    lblTextArea1.Text = TextArea1
                    lblTitle2.Text = lblTitle2_6
                    lblTextArea2.Text = TextArea2_6
                    PicGuide.Image = Game_LevelOfMoney_Guide
                Case 6
                    lblTextArea1.Text = TextArea1
                    lblTitle2.Text = lblTitle2_7
                    lblTextArea2.Text = TextArea2_7
                    PicGuide.Image = Lifeline5050_Guide
                Case 7
                    lblTextArea1.Text = TextArea1
                    lblTitle2.Text = lblTitle2_8
                    lblTextArea2.Text = TextArea2_8
                    PicGuide.Image = AudienceGraph_Guide
                Case 8
                    lblTextArea1.Text = TextArea1
                    lblTitle2.Text = lblTitle2_9
                    lblTextArea2.Text = TextArea2_9
                    PicGuide.Image = Phone_Guide
                Case 9
                    lblTextArea1.Text = TextArea1
                    lblTitle2.Text = lblTitle2_10
                    lblTextArea2.Text = TextArea2_10
                    PicGuide.Image = Finish_Guide
                Case 10
                    lblTextArea1.Text = TextArea1
                    lblTitle2.Text = lblTitle2_11
                    lblTextArea2.Text = TextArea2_11
                    PicGuide.Image = Leaderboard_Guide
                Case 11
                    lblTextArea1.Text = TextArea1
                    lblTitle2.Text = lblTitle2_12
                    lblTextArea2.Text = TextArea2_12
                    PicGuide.Image = LeaderboardOptions_Guide
            End Select

        Else

            ' Closes the form and the Start form is displayed to the user
            Me.Close()
            Start.Show()

        End If
    End Sub






    ' Shows the previous page to the user in the form
    Private Sub navigateBackwards_Click(sender As Object, e As EventArgs) Handles navigateBackwards.Click

        ' Tracks the page the user is viewing
        NavigationTracker -= 1


        ' Select case statement assigns values to each object when the user enters a previous page
        Select Case NavigationTracker
            Case -1

                ' Closes the form and the Start form is displayed to the user
                Me.Close()
                Start.Show()

            Case 0
                lblTextArea1.Text = TextArea1
                lblTitle2.Text = lblTitle2_1
                lblTextArea2.Text = TextArea2_1
                PicGuide.Image = Start_Guide
            Case 1
                lblTextArea1.Text = TextArea1
                lblTitle2.Text = lblTitle2_2
                lblTextArea2.Text = TextArea2_2
                PicGuide.Image = Start_EnterUsername_Guide
            Case 2
                lblTextArea1.Text = TextArea1
                lblTitle2.Text = lblTitle2_3
                lblTextArea2.Text = TextArea2_3
                PicGuide.Image = Game_Guide
            Case 3
                lblTextArea1.Text = TextArea1
                lblTitle2.Text = lblTitle2_4
                lblTextArea2.Text = TextArea2_4
                PicGuide.Image = Game_SelectAnswer_Guide
            Case 4
                lblTextArea1.Text = TextArea1
                lblTitle2.Text = lblTitle2_5
                lblTextArea2.Text = TextArea2_5
                PicGuide.Image = Game_CorrectAnswer_Guide
            Case 5
                lblTextArea1.Text = TextArea1
                lblTitle2.Text = lblTitle2_6
                lblTextArea2.Text = TextArea2_6
                PicGuide.Image = Game_LevelOfMoney_Guide
            Case 6
                lblTextArea1.Text = TextArea1
                lblTitle2.Text = lblTitle2_7
                lblTextArea2.Text = TextArea2_7
                PicGuide.Image = Lifeline5050_Guide
            Case 7
                lblTextArea1.Text = TextArea1
                lblTitle2.Text = lblTitle2_8
                lblTextArea2.Text = TextArea2_8
                PicGuide.Image = AudienceGraph_Guide
            Case 8
                lblTextArea1.Text = TextArea1
                lblTitle2.Text = lblTitle2_9
                lblTextArea2.Text = TextArea2_9
                PicGuide.Image = Phone_Guide
            Case 9
                lblTextArea1.Text = TextArea1
                lblTitle2.Text = lblTitle2_10
                lblTextArea2.Text = TextArea2_10
                PicGuide.Image = Finish_Guide
            Case 10
                lblTextArea1.Text = TextArea1
                lblTitle2.Text = lblTitle2_11
                lblTextArea2.Text = TextArea2_11
                PicGuide.Image = Leaderboard_Guide
        End Select

    End Sub






    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    'Event Handler to change the appearance of the forward navigation button when hovered over and when the mouse leaves it
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Async Sub navigateForwards_Enter(sender As Object, e As EventArgs) Handles navigateForwards.MouseEnter

        Cursor = Cursors.Hand

        ' Ensures the previous animation is aborted and this one is prioritised
        NavigationAnimationF_Forward_Abort = False
        NavigationAnimationF_Backward_Abort = True

        ' Conditional loop repeats block of code until the forward navigation button reaches its maximum width
        Do While navigateForwards.Width < targetWidth

            ' The width of the navigation button increases by 1 pixel per millisecond
            navigateForwards.Width += 1
            Await Task.Delay(1)

            ' The loop is aborted if the other navigation button is hovered over
            If NavigationAnimationF_Forward_Abort = True Then
                Exit Do
            End If

        Loop

    End Sub

    Private Async Sub navigateForwards_Leave(sender As Object, e As EventArgs) Handles navigateForwards.MouseLeave

        Cursor = Cursors.Default

        ' Ensures the previous animation is aborted and this one is prioritised
        NavigationAnimationF_Backward_Abort = False
        NavigationAnimationF_Forward_Abort = True

        ' Conditional loop repeats block of code until the forwards navigation button reaches its minimum width
        Do While navigateForwards.Width > minimumWidth

            ' The width of the navigation button decreases by 1 pixel per millisecond
            navigateForwards.Width -= 1
            Await Task.Delay(1)


            ' The loop is aborted if the other navigation button is hovered over
            If NavigationAnimationF_Backward_Abort = True Then
                Exit Do
            End If

        Loop

    End Sub

    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    'Event Handler to change the appearance of the backwards navigation button when hovered over and when the mouse leaves it
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Async Sub navigateBackwards_Enter(sender As Object, e As EventArgs) Handles navigateBackwards.MouseEnter

        Cursor = Cursors.Hand

        ' Ensures the previous animation is aborted and this one is prioritised
        NavigationAnimationB_Forward_Abort = False
        NavigationAnimationB_Backward_Abort = True

        ' Condition ensures the arrow does not extend past its maximum width
        Do While navigateBackwards.Width < targetWidth

            navigateBackwards.Location = New Point(navigateBackwards.Location.X - 1, navigateBackwards.Location.Y)

            navigateBackwards.Width += 1
            Await Task.Delay(1)

            ' The loop is aborted if the other navigation button is hovered over
            If NavigationAnimationB_Forward_Abort Then
                Exit Do
            End If

        Loop

    End Sub

    Private Async Sub navigateBackwards_Leave(sender As Object, e As EventArgs) Handles navigateBackwards.MouseLeave

        Cursor = Cursors.Default

        ' Ensures the previous animation is aborted and this one is prioritised
        NavigationAnimationB_Backward_Abort = False
        NavigationAnimationB_Forward_Abort = True


        Do While navigateBackwards.Width > minimumWidth

            navigateBackwards.Location = New Point(navigateBackwards.Location.X + 1, navigateBackwards.Location.Y)

            navigateBackwards.Width -= 1
            Await Task.Delay(1)

            ' The loop is aborted if the other navigation button is hovered over
            If NavigationAnimationB_Backward_Abort Then
                Exit Do
            End If

        Loop

    End Sub

    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    Sub HowToPlayUISetup()
    End Sub
End Class