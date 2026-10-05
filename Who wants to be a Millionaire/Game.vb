Imports System.Reflection.Emit
Imports System.Runtime.Remoting.Metadata
Imports System.Threading

Imports System.Data.OleDb

Public Class Game



    ' Declares an array of records that uses the Question data structure
    Dim Questions(150) As Question
    Dim Answers(150) As Answer


    ' Global Variables
    Dim continueGame As Boolean = False
    Dim confirmation As Boolean = False
    Dim correctAnswer As String = ""
    Dim buttonSelected As String = ""
    Dim moneyAchieved As Integer = 0
    Dim firstSafetyNet As Boolean = False
    Dim secondSafetyNet As Boolean = False

    Dim questionComplete As Boolean = False

    Dim lifelinePAF As Boolean = False
    Dim lifelineAudience As Boolean = False
    Dim lifeline5050 As Boolean = False

    Dim btnMouseLeaveIgnore As Boolean = False


    ' Determines whether the money panel should be shown or hidden when the toggle button is clicked
    Dim pnlMoneyCounter As Boolean = False







    ' Handles the form loading
    Private Async Sub Game_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        ' Ensures form is painted in memory before being displayed to the user
        Me.DoubleBuffered = True

        ' Paints the form's background
        AddHandler Me.Paint, AddressOf Form_Paint

        ' Used to produce a random index for the selectedIndex() array
        Dim rnd As New Random()

        ' Declares the connection to the database specified by the user
        Dim connectionString As String = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & Game_Database & ";"
        Dim connection As OleDbConnection
        Dim reader As OleDbDataReader

        connection = New OleDbConnection(connectionString)

        ' A query is made and a command is set to be executed when the connection is opened 
        Dim query As String = "SELECT Questions.QuestionID, Question, PhoneText, AudienceGraph, AnsID, Ans1, Ans2, Ans3, Ans4, CorrectAns, Difficulty, Answers.QuestionID FROM Questions, Answers WHERE Questions.QuestionID = Answers.QuestionID"
        Dim command As New OleDbCommand(query, connection)

        ' Used to track the position of data being read into the Questions and Answers arrays
        Dim counter As Integer = 0


        ' Stops any current audio playing and plays the selected audio in the background
        My.Computer.Audio.Stop()
        My.Computer.Audio.Play(GameBeginningAudio, AudioPlayMode.Background)

        ' Opens the connection to the database
        connection.Open()

        ' Executes the previously established command and stores the results in the reader variable
        reader = command.ExecuteReader()

        ' Traverses reader and assigns data to the respective elements inside the respective array of records
        While reader.Read()
            Questions(counter) = New Question With {.questionID = Int(reader("Questions.QuestionID")), .Question = reader("Question").ToString(), .PhoneText = reader("PhoneText").ToString(), .AudienceGraph = reader("AudienceGraph").ToString()}
            Answers(counter) = New Answer With {.AnsID = Int(reader("AnsID")), .Ans1 = reader("Ans1").ToString(), .Ans2 = reader("Ans2").ToString(), .Ans3 = reader("Ans3").ToString(), .Ans4 = reader("Ans4").ToString(), .CorrectAns = reader("CorrectAns").ToString(), .Money = Int(reader("Difficulty")), .questionID = Int(reader("Answers.QuestionID"))}

            ' Ensures data is read into the array of records from the next row in the reader variable
            counter += 1
        End While

        ' The reader variable is terminated
        reader.Close()

        ' Closes the connection to the database
        connection.Close()



        ' Variables that are only used within the following fixed loop
        Dim selectRandomIndex(9) As Integer
        Dim selectedIndex(14) As Integer
        Dim j As Integer = 0



        ' This fixed loop has 150 iterations, in every 10 iterations, a random index is selected which will be used to derive data from the Questions() and Answers() arrays.
        For index As Integer = 0 To 149

            ' Condition executes block of code every tenth iteration of the fixed loop
            If index Mod 10 = 0 Then

                ' The selectRandomIndex array is populated with the past 10 elements which have been traversed.
                For k As Integer = 0 To 9

                    ' Condition ensures that indices which are outside the bounds of the selectRandomIndex array are not assigned
                    If index + k <= 149 Then
                        selectRandomIndex(k) = index + k
                    End If

                Next

                ' A random index from the selectRandomIndex() array is stored in the selectedIndex() array
                selectedIndex(j) = index + rnd.Next(0, 10)

                ' The counter for selectedIndex is incremented
                j += 1

            End If

        Next



        ' The randomly selected indices stored within the selectedIndex() array are used to retrieve data from the Questions() and Answers() arrays and assign the data to questionsSelected() and answersSelected() arrays.
        For i As Integer = 0 To 14
            questionsSelected(i) = New Question With {.questionID = Questions(selectedIndex(i)).questionID, .Question = Questions(selectedIndex(i)).Question, .PhoneText = Questions(selectedIndex(i)).PhoneText, .AudienceGraph = Questions(selectedIndex(i)).AudienceGraph}
            answersSelected(i) = New Answer With {.AnsID = Answers(selectedIndex(i)).AnsID, .Ans1 = Answers(selectedIndex(i)).Ans1, .Ans2 = Answers(selectedIndex(i)).Ans2, .Ans3 = Answers(selectedIndex(i)).Ans3, .Ans4 = Answers(selectedIndex(i)).Ans4, .CorrectAns = Answers(selectedIndex(i)).CorrectAns, .Money = Answers(selectedIndex(i)).Money, .questionID = Answers(selectedIndex(i)).questionID}
        Next


        ' Paints the desired text onto the specified objects
        ButtonText_Paint(txtQuestion, questionsSelected(levelOfMoney).Question, QuestionBox_fontsize, Color.White, btn_Standard)
        ButtonText_Paint(btnA, answersSelected(levelOfMoney).Ans1, Btn_Standardfontsize, Color.White, btn_Standard)
        ButtonText_Paint(btnB, answersSelected(levelOfMoney).Ans2, Btn_Standardfontsize, Color.White, btn_Standard)
        ButtonText_Paint(btnC, answersSelected(levelOfMoney).Ans3, Btn_Standardfontsize, Color.White, btn_Standard)
        ButtonText_Paint(btnD, answersSelected(levelOfMoney).Ans4, Btn_Standardfontsize, Color.White, btn_Standard)

        ' Paints the desired text onto the specified buttons
        ButtonText_Paint(btnWalkAway, "Walk Away", 8, Color.White, Nothing, True)
        ButtonText_Paint(btnToggleMoneyPanelVisibility, "<", 8, Color.Black, Nothing, True)

        ' Paints the desired text onto the specified objects
        ButtonText_Paint(pic1000000, "          15                                   £1 MILLION                               ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic500000, "      14                                   £500,000                                 ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic250000, "      13                                   £250,000                                 ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic125000, "      12                                   £125,000                                 ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic64000, "    11                                   £64,000                                  ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic32000, "    10                                   £32,000                                  ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic16000, "     9                                    £16,000                                  ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic8000, "   8                                    £8,000                                   ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic4000, "   7                                    £4,000                                   ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic2000, "   6                                    £2,000                                   ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic1000, "   5                                    £1,000                                   ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic500, "4                                    £500                                     ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic300, "3                                    £300                                     ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic200, "2                                    £200                                     ", 8, Color.White, Nothing, True)
        ButtonText_Paint(pic100, "1                                    £100                                     ", 8, Color.White, Nothing, True)

        ' The money panel is brought to the front to the screen so it is not overlapped by other objects on the form
        pnlMoney.BringToFront()


        Await Task.Delay(2000)

        ' Stops any current audio playing and plays the selected audio in the background
        My.Computer.Audio.Stop()
        My.Computer.Audio.Play(WinAudio_100_to_1000, AudioPlayMode.BackgroundLoop)

    End Sub





    ' Handles the user selecting the correct answer
    Private Async Sub ansCorrect(btnSelected, levelAchieved)

        ' The game moves onto the next question and set of answers if the levelofmoney is below 14 (£1000000)
        If levelOfMoney < 14 Then

            ' Changes the background color of the amount of money the player has earned to green, and changes the background color of the money the player is now competing for to orange.
            Select Case levelAchieved
                Case 0
                    pic100.BackColor = Color.Green
                    pic200.BackColor = Color.Orange
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_100_to_1000, AudioPlayMode.BackgroundLoop)
                Case 1
                    pic200.BackColor = Color.Green
                    pic300.BackColor = Color.Orange
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_100_to_1000, AudioPlayMode.BackgroundLoop)
                Case 2
                    pic300.BackColor = Color.Green
                    pic500.BackColor = Color.Orange
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_100_to_1000, AudioPlayMode.BackgroundLoop)
                Case 3
                    pic500.BackColor = Color.Green
                    pic1000.BackColor = Color.Orange
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_100_to_1000, AudioPlayMode.BackgroundLoop)
                Case 4
                    pic1000.BackColor = Color.Green
                    pic2000.BackColor = Color.Orange
                    firstSafetyNet = True
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_2000_to_32000, AudioPlayMode.BackgroundLoop)
                Case 5
                    pic2000.BackColor = Color.Green
                    pic4000.BackColor = Color.Orange
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_2000_to_32000, AudioPlayMode.BackgroundLoop)
                Case 6
                    pic4000.BackColor = Color.Green
                    pic8000.BackColor = Color.Orange
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_2000_to_32000, AudioPlayMode.BackgroundLoop)
                Case 7
                    pic8000.BackColor = Color.Green
                    pic16000.BackColor = Color.Orange
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_2000_to_32000, AudioPlayMode.BackgroundLoop)
                Case 8
                    pic16000.BackColor = Color.Green
                    pic32000.BackColor = Color.Orange
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_2000_to_32000, AudioPlayMode.BackgroundLoop)
                Case 9
                    pic32000.BackColor = Color.Green
                    pic64000.BackColor = Color.Orange
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_64000, AudioPlayMode.BackgroundLoop)
                    secondSafetyNet = True
                Case 10
                    pic64000.BackColor = Color.Green
                    pic125000.BackColor = Color.Orange
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_125000_to_250000, AudioPlayMode.BackgroundLoop)
                Case 11
                    pic125000.BackColor = Color.Green
                    pic250000.BackColor = Color.Orange
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_125000_to_250000, AudioPlayMode.BackgroundLoop)
                Case 12
                    pic250000.BackColor = Color.Green
                    pic500000.BackColor = Color.Orange
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_500000, AudioPlayMode.BackgroundLoop)
                Case 13
                    pic500000.BackColor = Color.Green
                    pic1000000.BackColor = Color.Orange
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(WinAudio_1000000, AudioPlayMode.BackgroundLoop)
            End Select

            ' List of assignments removes the visibility of the connmectors to all visible buttons
            btnAConnector.Visible = False
            btnBConnector.Visible = False
            btnCConnector.Visible = False
            btnDConnector.Visible = False
            txtQuestionConnector1.Visible = False
            txtQuestionConnector2.Visible = False

            ' List of assignments removes the visibility of most previously visible buttons
            btnA.Visible = False
            btnB.Visible = False
            btnC.Visible = False
            btnD.Visible = False
            txtQuestion.Visible = False
            btnToggleMoneyPanelVisibility.Visible = False

            ' Lifelines are disabled until the user continues the game or walks away
            img5050.Enabled = False
            imgAudience.Enabled = False
            imgPhone.Enabled = False

            'The money display and the two options the user now has are made visible
            btnContinue.Visible = True
            btnWalkAway2.Visible = True
            DisplayMoneyEarned.Visible = True

            ' Hides money panel
            pnlMoney.Location = New Point(1237, 0)
            pnlMoneyCounter = False

            ' These assignments make the connectors for the money display visible
            DisplayMoneyEarnedConnection1.Visible = True
            DisplayMoneyEarnedConnection2.Visible = True

            ' Brings a specific connection to the front to fix an issue where invisible objects overlapped it
            DisplayMoneyEarnedConnection2.BringToFront()



            ' Paints the desired text onto the specified buttons
            ButtonText_Paint(DisplayMoneyEarned, "£" & moneyAmount(levelOfMoney), 30, Color.White, QuestionBox)
            ButtonText_Paint(btnContinue, "Continue", 14, Color.White, btn_Standard)
            ButtonText_Paint(btnWalkAway2, "Walk Away", 14, Color.White, btn_Standard)


            ' The code which is past this loop is not executed until the user decides to continue the game
            Do
                Await Task.Delay(500)
            Loop While continueGame = False

            ' Resets continueGame to it's initial value so the user is again faced with the decision to continue the game if they answer another question correctly
            continueGame = False

            ' List of assignments enables the answer buttons
            btnA.Enabled = True
            btnB.Enabled = True
            btnC.Enabled = True
            btnD.Enabled = True

            ' List of assignments restores the visibility of invisible buttons and objects
            btnA.Visible = True
            btnB.Visible = True
            btnC.Visible = True
            btnD.Visible = True
            txtQuestion.Visible = True
            btnToggleMoneyPanelVisibility.Visible = True

            ' List of assignments restores the visibility of invisible connectors
            btnAConnector.Visible = True
            btnBConnector.Visible = True
            btnCConnector.Visible = True
            btnDConnector.Visible = True
            txtQuestionConnector1.Visible = True
            txtQuestionConnector2.Visible = True

            ' These assignments make the connectors for the money display invisible
            DisplayMoneyEarnedConnection1.Visible = False
            DisplayMoneyEarnedConnection2.Visible = False

            'The money display and the two options the user had to choose from are made invisible
            DisplayMoneyEarned.Visible = False
            btnContinue.Visible = False
            btnWalkAway2.Visible = False


            ' Increments the level of money to show that the player has moved to the next level
            levelOfMoney += 1

            ' Paints the desired text onto the specified buttons
            ButtonText_Paint(txtQuestion, questionsSelected(levelOfMoney).Question, QuestionBox_fontsize, Color.White, QuestionBox)
            ButtonText_Paint(btnA, answersSelected(levelOfMoney).Ans1, Btn_Standardfontsize, Color.White, btn_Standard)
            ButtonText_Paint(btnB, answersSelected(levelOfMoney).Ans2, Btn_Standardfontsize, Color.White, btn_Standard)
            ButtonText_Paint(btnC, answersSelected(levelOfMoney).Ans3, Btn_Standardfontsize, Color.White, btn_Standard)
            ButtonText_Paint(btnD, answersSelected(levelOfMoney).Ans4, Btn_Standardfontsize, Color.White, btn_Standard)

            ' Ensures that answer buttons can be pressed again after the new question is loaded
            btnMouseLeaveIgnore = False

        Else

            Finish.Show()

            ' Changes background colour to green
            pic1000000.BackColor = Color.Green

            ' Sets the winning text to be shown when the user enters the Finish form
            Finish.lblMoneyEarned.Text = "£" & moneyAmount(levelOfMoney)
            Finish.lblFinish.Text = "Congratulations, " & Username & ", you have emerged victorious!!"

            ' If the player has answered the final question, they are taken to the finish form to be congratulated, causing the game form to close.
            moneyEarned = moneyAmount(levelOfMoney)

            ' Closes the form and the Finish form is displayed to the user
            Me.Close()

        End If

        ' Lifelines enabled again if not previously used
        If lifeline5050 = False Then
            img5050.Enabled = True
        End If

        If lifelineAudience = False Then
            imgAudience.Enabled = True
        End If

        If lifelinePAF = False Then
            imgPhone.Enabled = True
        End If
    End Sub



    Private Async Sub btnFlash(btn As PictureBox, btnName As String, selectedAnswer As String, correctAnswer As String)

        ' The questionConfirmation form is displayed to the user
        questionConfirmation.Show()

        ' Lifelines are disabled while user confirms their answer
        img5050.Enabled = False
        imgAudience.Enabled = False
        imgPhone.Enabled = False

        ' Contains the text stored by the 4 answers which is used to determine the correct answer later
        Dim Answers = {answersSelected(levelOfMoney).Ans1, answersSelected(levelOfMoney).Ans2, answersSelected(levelOfMoney).Ans3, answersSelected(levelOfMoney).Ans4}

        ' Signifies the button has been selected and that the user is waiting to confirm 
        ButtonText_Paint(btn, selectedAnswer, Btn_Standardfontsize, Color.White, btn_Selected)

        ' The code past this loop is not executed until either the answer is confirmed or the user chooses to select another answer
        Do
            Await Task.Delay(100)
        Loop While Not btnconfirmationNo AndAlso Not btnconfirmationYes

        ' If the answer has been confirmed by the user, the inside block of code is executed
        If btnconfirmationYes Then

            ' If the selected answer by the user is equal to the correct answer, the inside block of code is executed
            If selectedAnswer = correctAnswer Then

                ' The animation for the correct answer is played
                For i As Integer = 0 To 3
                    ButtonText_Paint(btn, selectedAnswer, Btn_Standardfontsize, Color.White, btn_Correct)
                    Await Task.Delay(100)
                    ButtonText_Paint(btn, selectedAnswer, Btn_Standardfontsize, Color.White, btn_Selected)
                    Await Task.Delay(100)
                Next

                ' The button is signified to be correct
                ButtonText_Paint(btn, selectedAnswer, Btn_Standardfontsize, Color.White, btn_Correct)

                ' Stops any current audio playing and plays the selected audio in the background
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(CorrectAnswerAudio, AudioPlayMode.Background)

                Await Task.Delay(2000)

                ' Calls the ansCorrect subprocedure to handle the correct answer
                ansCorrect(btnName, levelOfMoney)

            Else ' If the selected answer by the user is not equal to the correct answer, the inside block of code is executed

                ' Fixed loop to determine the button with the correct answer
                For i As Integer = 0 To 3

                    ' If the condition is true, the block of code inside is executed
                    If Answers(i) = correctAnswer Then

                        ' Fixed loop to play an animation for the incorrect answer
                        For j As Integer = 0 To 3

                            ' Selects the button to animate based on the iteration of the loop
                            Select Case i
                                Case 0
                                    ButtonText_Paint(btnA, Answers(i), Btn_Standardfontsize, Color.White, btn_Correct)
                                    Await Task.Delay(100)
                                    ButtonText_Paint(btnA, Answers(i), Btn_Standardfontsize, Color.White, btn_Standard)
                                    Await Task.Delay(100)
                                Case 1
                                    ButtonText_Paint(btnB, Answers(i), Btn_Standardfontsize, Color.White, btn_Correct)
                                    Await Task.Delay(100)
                                    ButtonText_Paint(btnB, Answers(i), Btn_Standardfontsize, Color.White, btn_Standard)
                                    Await Task.Delay(100)
                                Case 2
                                    ButtonText_Paint(btnC, Answers(i), Btn_Standardfontsize, Color.White, btn_Correct)
                                    Await Task.Delay(100)
                                    ButtonText_Paint(btnC, Answers(i), Btn_Standardfontsize, Color.White, btn_Standard)
                                    Await Task.Delay(100)
                                Case 3
                                    ButtonText_Paint(btnD, Answers(i), Btn_Standardfontsize, Color.White, btn_Correct)
                                    Await Task.Delay(100)
                                    ButtonText_Paint(btnD, Answers(i), Btn_Standardfontsize, Color.White, btn_Standard)
                                    Await Task.Delay(100)
                            End Select

                        Next

                    End If
                Next

                ' Stops any current audio playing and plays the selected audio in the background
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(WrongAnswerAudio, AudioPlayMode.Background)

                Await Task.Delay(2000)

                ' Calls the ansIncorrect subprocedure to handle the wrong answer
                ansIncorrect(btnName)

            End If
        Else ' If the user decides not to confirm the answer, the inside block of code is executed

            ' The selected answer has returned to its intitial unselected format and buttons can now be hovered over by the user
            ButtonText_Paint(btn, selectedAnswer, Btn_Standardfontsize, Color.White, btn_Standard)
            btnMouseLeaveIgnore = False

        End If

        ' The variables handling answer confirmation are reset to their initial values
        btnconfirmationNo = False
        btnconfirmationYes = False

        ' Lifelines are re-enabled if they haven't already been used
        If lifeline5050 = False Then
            img5050.Enabled = True
        End If

        If lifelineAudience = False Then
            imgAudience.Enabled = True
        End If

        If lifelinePAF = False Then
            imgPhone.Enabled = True
        End If

    End Sub


    ' Handles the user selecting the incorrect answer
    Private Sub ansIncorrect(btnSelected)

        If secondSafetyNet = True Then ' If the second safety net was reached by the user, the corresponding data is uploaded to the Finish form for that safety net

            Finish.Show()

            ' Text to be shown to the user is uploaded to the Finish form
            Finish.lblMoneyEarned.Text = "£" & moneyAmount(9)
            Finish.lblFinish.Text = "Congratulations, " & Username & ", thank you for participating!"

            ' Saves the money earned by the user to the leaderboard
            moneyEarned = moneyAmount(9)

            ' Closes the form and the Finish form is displayed to the user

            Me.Close()

        ElseIf firstSafetyNet = True And secondSafetyNet = False Then ' If instead the first safety net was reached by the user, the corresponding data is uploaded to the Finish form for that safety net

            Finish.Show()

            ' Text to be shown to the user is uploaded to the Finish form
            Finish.lblMoneyEarned.Text = "£" & moneyAmount(4)
            Finish.lblFinish.Text = "Congratulations, " & Username & ", thank you for participating!"

            ' Saves the money earned by the user to the leaderboard
            moneyEarned = moneyAmount(4)

            ' Closes the form and the Finish form is displayed to the user
            Me.Close()

        Else ' If no safety net was reached by the user, the corresponding data is uploaded to the Finish form

            Finish.Show()

            ' Text to be shown to the user is uploaded to the Finish form
            Finish.lblMoneyEarned.Text = "£0"
            Finish.lblFinish.Text = "Defeat, better luck next time, " & Username & ", thank you for participating!"

            ' Closes the form and the Finish form is displayed to the user
            Me.Close()


        End If

    End Sub





    ' Toggles the visibility of the money panel when the toggle button is clicked by the user
    Private Sub btnToggleMoneyPanelVisibility_Click(sender As Object, e As EventArgs) Handles btnToggleMoneyPanelVisibility.Click

        If pnlMoneyCounter = True Then ' Hides the money panel
            pnlMoney.Location = New Point(1237, 0)
            pnlMoneyCounter = False

        ElseIf pnlMoneyCounter = False Then ' Shows the money panel
            pnlMoney.Location = New Point(970, 0)
            pnlMoneyCounter = True
        End If
    End Sub






    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to react to button clicks
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub img5050_Click(sender As Object, e As EventArgs) Handles img5050.Click

        ' The 50-50 lifeline can no longer be used
        img5050.Enabled = False
        lifeline5050 = True

        ' Variables store avaialble buttons, answers, and the correct answer
        Dim buttons() As PictureBox = {btnA, btnB, btnC, btnD}
        Dim Answers = {answersSelected(levelOfMoney).Ans1, answersSelected(levelOfMoney).Ans2, answersSelected(levelOfMoney).Ans3, answersSelected(levelOfMoney).Ans4}
        Dim correctAnswer As String = answersSelected(levelOfMoney).CorrectAns

        ' Stores the index of the correct answer
        Dim correctIndex = 0

        ' Used to track the element in the incorrectIndices array
        Dim counter As Integer = 0

        ' Find index of correct answer (0 to 3)
        For i As Integer = 0 To 3
            If Answers(i) = correctAnswer Then
                correctIndex = i
            End If
        Next

        ' Get list of indices for incorrect answers
        Dim incorrectIndices(2) As Integer
        For i As Integer = 0 To 3
            If i <> correctIndex Then
                incorrectIndices(counter) = i
                counter += 1
            End If
        Next

        ' Determines what index is removed
        Dim rnd As New Random()

        ' Used to remove two incorrect answers from the Game form
        For i As Integer = 0 To 1
            ' Stores the index to remove
            Dim indexToRemove As Integer

            ' Repeats until an index is selected which hasn't been removed
            Do
                indexToRemove = rnd.Next(0, incorrectIndices.Length - 1)
            Loop While incorrectIndices(indexToRemove) = -1

            ' The removed index disables the corresponding button and makes it's image 'btn_Removed'
            buttons(incorrectIndices(indexToRemove)).Image = btn_Removed
            buttons(incorrectIndices(indexToRemove)).Enabled = False

            ' Signifies that the specific index can no longer be selected
            incorrectIndices(indexToRemove) = -1

        Next


    End Sub

    Private Sub imgPhone_Click(sender As Object, e As EventArgs) Handles imgPhone.Click

        ' The phone lifeline can no longer be used
        imgPhone.Enabled = False
        lifelinePAF = True

        ' The current form is hidden and the phone form is shown to the user
        Me.Hide()
        Phone.Show()

    End Sub

    Private Sub imgAudience_Click(sender As Object, e As EventArgs) Handles imgAudience.Click
        ' The audience lifeline can no longer be used
        imgAudience.Enabled = False
        lifelineAudience = True

        ' The Audience form is shown to the user
        Audience.Show()

    End Sub

    Private Sub btnWalkAway_Click(sender As Object, e As EventArgs) Handles btnWalkAway.Click


        If levelOfMoney > 0 Then ' If the first question has been answered, the block of code inside is executed

            ' A message box is sent to the user which asks them to confirm walking away
            Dim walkAway = MessageBox.Show("Are you sure you want to walk away with" & " £" & moneyAmount(levelOfMoney - 1), "Walk away", MessageBoxButtons.YesNo)

            ' If the user confirmed to walk away, the block of code inside is executed
            If walkAway = DialogResult.Yes Then

                ' Text to be shown to the user is uploaded to the Finish form
                Finish.lblMoneyEarned.Text = "£" & moneyAmount(levelOfMoney - 1)
                Finish.lblFinish.Text = "Congratulations, " & Username & ", thank you for participating!"

                moneyEarned = moneyAmount(levelOfMoney - 1)

                ' Closes the form and the Finish form is displayed to the user
                Finish.Show()
                Me.Close()

            End If

        Else ' If the first question has not been answered, a message box is shown to the user which implies they must answer the first question 
            MessageBox.Show("You must complete the first question, why would you want to walk away with nothing?")
        End If

    End Sub

    Private Sub btnWalkAway2_Click(sender As Object, e As EventArgs) Handles btnWalkAway2.Click

        ' A message box is sent to the user which asks them to confirm walking away
        Dim walkAway = MessageBox.Show("Are you sure you want to walk away with" & " £" & moneyAmount(levelOfMoney), "Walk away", MessageBoxButtons.YesNo)

        ' If the user confirmed to walk away, the block of code inside is executed
        If walkAway = DialogResult.Yes Then

            ' Text to be shown to the user is uploaded to the Finish form
            Finish.lblMoneyEarned.Text = "£" & moneyAmount(levelOfMoney)
            Finish.lblFinish.Text = "Congratulations, " & Username & ", thank you for participating!"

            moneyEarned = moneyAmount(levelOfMoney)

            ' Closes the form and the Finish form is displayed to the user
            Finish.Show()
            Me.Close()

        End If

    End Sub

    Private Sub btnContinue_Click(sender As Object, e As EventArgs) Handles btnContinue.Click
        continueGame = True
    End Sub

    Private Sub btnA_Click(sender As Object, e As EventArgs) Handles btnA.Click
        ' If the button can be clicked, the block of code inside is executed
        If btnMouseLeaveIgnore = False Then
            ButtonText_Paint(btnA, answersSelected(levelOfMoney).Ans1, Btn_Standardfontsize, Color.White, btn_Selected)
            btnFlash(btnA, "btnA", answersSelected(levelOfMoney).Ans1, answersSelected(levelOfMoney).CorrectAns)

            ' Buttons can no longer be pressed until the user confirms their answer
            btnMouseLeaveIgnore = True
        End If
    End Sub

    Private Sub btnB_Click(sender As Object, e As EventArgs) Handles btnB.Click
        ' If the button can be clicked, the block of code inside is executed
        If btnMouseLeaveIgnore = False Then
            ButtonText_Paint(btnB, answersSelected(levelOfMoney).Ans1, Btn_Standardfontsize, Color.White, btn_Selected)
            btnFlash(btnB, "btnB", answersSelected(levelOfMoney).Ans2, answersSelected(levelOfMoney).CorrectAns)

            ' Buttons can no longer be pressed until the user confirms their answer
            btnMouseLeaveIgnore = True
        End If
    End Sub

    Private Sub btnC_Click(sender As Object, e As EventArgs) Handles btnC.Click
        ' If the button can be clicked, the block of code inside is executed
        If btnMouseLeaveIgnore = False Then
            ButtonText_Paint(btnC, answersSelected(levelOfMoney).Ans1, Btn_Standardfontsize, Color.White, btn_Selected)
            btnFlash(btnC, "btnC", answersSelected(levelOfMoney).Ans3, answersSelected(levelOfMoney).CorrectAns)

            ' Buttons can no longer be pressed until the user confirms their answer
            btnMouseLeaveIgnore = True
        End If
    End Sub

    Private Sub btnD_Click(sender As Object, e As EventArgs) Handles btnD.Click
        ' If the button can be clicked, the block of code inside is executed
        If btnMouseLeaveIgnore = False Then
            ButtonText_Paint(btnD, answersSelected(levelOfMoney).Ans1, Btn_Standardfontsize, Color.White, btn_Selected)
            btnFlash(btnD, "btnD", answersSelected(levelOfMoney).Ans4, answersSelected(levelOfMoney).CorrectAns)

            ' Buttons can no longer be pressed until the user confirms their answer
            btnMouseLeaveIgnore = True
        End If
    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------





    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to change the appearance of buttons when hovered over and when the mouse leaves them
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub img5050_Enter(sender As Object, e As EventArgs) Handles img5050.MouseEnter
        Cursor = Cursors.Hand
    End Sub

    Private Sub imgPhone_Enter(sender As Object, e As EventArgs) Handles imgPhone.MouseEnter
        Cursor = Cursors.Hand
    End Sub
    Private Sub imgAudience_Enter(sender As Object, e As EventArgs) Handles imgAudience.MouseEnter
        Cursor = Cursors.Hand
    End Sub

    Private Sub img5050_Leave(sender As Object, e As EventArgs) Handles img5050.MouseLeave
        Cursor = Cursors.Default
    End Sub

    Private Sub imgPhone_Leave(sender As Object, e As EventArgs) Handles imgPhone.MouseLeave
        Cursor = Cursors.Default
    End Sub
    Private Sub imgAudience_Leave(sender As Object, e As EventArgs) Handles imgAudience.MouseLeave
        Cursor = Cursors.Default
    End Sub

    Private Sub btnContinue_Enter(sender As Object, e As EventArgs) Handles btnContinue.MouseEnter
        Cursor = Cursors.Hand
        ButtonText_Paint(btnContinue, "Continue", 14, Color.White, btn_Selected)
    End Sub
    Private Sub btnContinue_Leave(sender As Object, e As EventArgs) Handles btnContinue.MouseLeave
        Cursor = Cursors.Default
        ButtonText_Paint(btnContinue, "Continue", 14, Color.White, btn_Standard)
    End Sub

    Private Sub btnWalkAway2_Enter(sender As Object, e As EventArgs) Handles btnWalkAway2.MouseEnter
        Cursor = Cursors.Hand
        ButtonText_Paint(btnWalkAway2, "Walk Away", 14, Color.White, btn_Selected)
    End Sub
    Private Sub btnWalkAway2_Leave(sender As Object, e As EventArgs) Handles btnWalkAway2.MouseLeave
        Cursor = Cursors.Default
        ButtonText_Paint(btnWalkAway2, "Walk Away", 14, Color.White, btn_Standard)
    End Sub

    Private Sub btnWalkAway_Enter(sender As Object, e As EventArgs) Handles btnWalkAway.MouseEnter
        Cursor = Cursors.Hand
        btnWalkAway.BackColor = Color.Orange
        ButtonText_Paint(btnWalkAway, "Walk Away", 8, Color.White, Nothing, True)

    End Sub

    Private Sub btnWalkAway_Leave(sender As Object, e As EventArgs) Handles btnWalkAway.MouseLeave
        Cursor = Cursors.Default
        btnWalkAway.BackColor = Color.Transparent
        ButtonText_Paint(btnWalkAway, "Walk Away", 8, Color.White, Nothing, True)
    End Sub

    Private Sub btnA_Enter(sender As Object, e As EventArgs) Handles btnA.MouseEnter
        ' If the button can be interacted with, the block of code inside is executed
        If btnMouseLeaveIgnore = False Then
            Cursor = Cursors.Hand
            ButtonText_Paint(btnA, answersSelected(levelOfMoney).Ans1, Btn_Standardfontsize, Color.White, btn_Selected)
        End If
    End Sub

    Private Sub btnB_Enter(sender As Object, e As EventArgs) Handles btnB.MouseEnter
        ' If the button can be interacted with, the block of code inside is executed
        If btnMouseLeaveIgnore = False Then
            Cursor = Cursors.Hand
            ButtonText_Paint(btnB, answersSelected(levelOfMoney).Ans2, Btn_Standardfontsize, Color.White, btn_Selected)
        End If
    End Sub

    Private Sub btnC_Enter(sender As Object, e As EventArgs) Handles btnC.MouseEnter
        ' If the button can be interacted with, the block of code inside is executed
        If btnMouseLeaveIgnore = False Then
            Cursor = Cursors.Hand
            ButtonText_Paint(btnC, answersSelected(levelOfMoney).Ans3, Btn_Standardfontsize, Color.White, btn_Selected)
        End If
    End Sub

    Private Sub btnD_Enter(sender As Object, e As EventArgs) Handles btnD.MouseEnter
        ' If the button can be interacted with, the block of code inside is executed
        If btnMouseLeaveIgnore = False Then
            Cursor = Cursors.Hand
            ButtonText_Paint(btnD, answersSelected(levelOfMoney).Ans4, Btn_Standardfontsize, Color.White, btn_Selected)
        End If
    End Sub

    Private Sub btnA_Leave(sender As Object, e As EventArgs) Handles btnA.MouseLeave
        Cursor = Cursors.Default

        ' If the button can be interacted with, the block of code inside is executed
        If btnMouseLeaveIgnore = False Then
            ButtonText_Paint(btnA, answersSelected(levelOfMoney).Ans1, Btn_Standardfontsize, Color.White, btn_Standard)
        End If
    End Sub

    Private Sub btnB_Leave(sender As Object, e As EventArgs) Handles btnB.MouseLeave
        Cursor = Cursors.Default

        ' If the button can be interacted with, the block of code inside is executed
        If btnMouseLeaveIgnore = False Then
            ButtonText_Paint(btnB, answersSelected(levelOfMoney).Ans2, Btn_Standardfontsize, Color.White, btn_Standard)
        End If
    End Sub

    Private Sub btnC_Leave(sender As Object, e As EventArgs) Handles btnC.MouseLeave
        Cursor = Cursors.Default

        ' If the button can be interacted with, the block of code inside is executed
        If btnMouseLeaveIgnore = False Then
            ButtonText_Paint(btnC, answersSelected(levelOfMoney).Ans3, Btn_Standardfontsize, Color.White, btn_Standard)
        End If
    End Sub

    Private Sub btnD_Leave(sender As Object, e As EventArgs) Handles btnD.MouseLeave
        Cursor = Cursors.Default

        ' If the button can be interacted with, the block of code inside is executed
        If btnMouseLeaveIgnore = False Then
            ButtonText_Paint(btnD, answersSelected(levelOfMoney).Ans4, Btn_Standardfontsize, Color.White, btn_Standard)
        End If
    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    Sub GameUISetup()
        

        'Additional precautions to ensure designer has no images preloaded to objects prior to the application running
        img5050.Image = GlobalVars.lifeline5050
        imgAudience.Image = GlobalVars.lifelineAudience
        imgPhone.Image = GlobalVars.lifelinePAF
        imgMillionaireLogo.Image = logo
        DisplayMoneyEarned.Image = QuestionBox
        btnContinue.Image = btn_Standard
        btnWalkAway2.Image = btn_Standard
        txtQuestion.Image = QuestionBox
        btnA.Image = btn_Standard
        btnB.Image = btn_Standard
        btnC.Image = btn_Standard
        btnD.Image = btn_Standard

        txtQuestionConnector1.Image = btnConnector
        txtQuestionConnector2.Image = btnConnector

        DisplayMoneyEarnedConnection1.Image = btnConnector
        DisplayMoneyEarnedConnection2.Image = btnConnector

        btnAConnector.Image = btnConnector
        btnBConnector.Image = btnConnector
        btnCConnector.Image = btnConnector
        btnDConnector.Image = btnConnector
    End Sub

End Class
