Public Class Phone
    ' Global Variables
    Dim correctAnswer As Char = ""





    ' Handles the form loading
    Private Async Sub Phone_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Ensures form is painted in memory before being displayed to the user
        Me.DoubleBuffered = True

        ' Paints the form's background
        AddHandler Me.Paint, AddressOf Form_Paint


        'Additional precautions to ensure designer has no images preloaded to objects prior to the application running
        imgPhone.Image = lifelinePAF
        btnPhoneReturn.Image = btn_Standard

        PhoneUISetup()

        ' Paints the desired text onto the specified button
        ButtonText_Paint(btnPhoneReturn, "Return", 12, Color.White, btn_Standard)

        ' Determines the correct answer based on what answer matches the correct answer
        If answersSelected(levelOfMoney).Ans1 = answersSelected(levelOfMoney).CorrectAns Then
            correctAnswer = "A"
        ElseIf answersSelected(levelOfMoney).Ans2 = answersSelected(levelOfMoney).CorrectAns Then
            correctAnswer = "B"
        ElseIf answersSelected(levelOfMoney).Ans3 = answersSelected(levelOfMoney).CorrectAns Then
            correctAnswer = "C"
        ElseIf answersSelected(levelOfMoney).Ans4 = answersSelected(levelOfMoney).CorrectAns Then
            correctAnswer = "D"
        End If

        ' Stores the response produced by the function to be displayed to the user
        Dim response As String = GenerateResponse(correctAnswer)

        ' Displays the following text
        txtPhoneAns.Text = "Connecting you to Martin Lotarewicz..." + Environment.NewLine

        ' After a second of delay, the name of the caller and the response is concatenated and displayed to the user
        Await Task.Delay(1000)
        txtPhoneAns.Text += "Martin: " + response

    End Sub





    ' Creates the response which will be displayed to the user
    Function GenerateResponse(ByVal correctAnswer As String) As String

        ' Variables determine whether the correct answer is shown to the user
        Dim rnd As New Random()
        Dim correctnessChance As Decimal = 1

        ' Stores the answer, answers, and the final response returned to the user
        Dim answer As String = ""
        Dim answerOptions() As Char = {"A", "B", "C", "D"}
        Dim phoneResponse As String = ""

        ' Determines the chance of the answer provided to be correct based on the level of money the user is currently on
        If levelOfMoney >= 0 And levelOfMoney <= 5 Then
            correctnessChance = 0.92
        ElseIf levelOfMoney >= 6 And levelOfMoney <= 10 Then
            correctnessChance = 0.7
        ElseIf levelOfMoney >= 11 And levelOfMoney <= 15 Then
            correctnessChance = 0.45
        End If

        ' If the random number produced is below the value assigned to correctnessChance, the answer is correct. Otherwise, one of the other three answers is selected
        If rnd.NextDouble() <= correctnessChance Then
            answer = correctAnswer
        Else
            Do
                answer = answerOptions(rnd.Next(0, 4))
            Loop While answer = correctAnswer
        End If

        ' The response is concatenated with the current level of money and the answer and returned to the user.
        phoneResponse = "I'm not 100% certain whether this is correct, but if £" + Str(moneyAmount(levelOfMoney)) + " is on the line, it appears that " + answer + " should be the answer you are searching for..."
        Return phoneResponse

    End Function






    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to react to button clicks
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub btnPhoneReturn_Click(sender As Object, e As EventArgs) Handles btnPhoneReturn.Click

        ' Closes the form and the Game form is displayed to the user
        Close()
        Game.Show()

    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------






    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to change the appearance of buttons when hovered over and when the mouse leaves them
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub btnPhoneReturn_Enter(sender As Object, e As EventArgs) Handles btnPhoneReturn.MouseEnter
        Cursor = Cursors.Hand
        ButtonText_Paint(btnPhoneReturn, "Return", Btn_Standardfontsize, Color.White, btn_Selected)
    End Sub

    Private Sub btnPhoneReturn_Leave(sender As Object, e As EventArgs) Handles btnPhoneReturn.MouseLeave
        Cursor = Cursors.Default
        ButtonText_Paint(btnPhoneReturn, "Return", Btn_Standardfontsize, Color.White, btn_Standard)
    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    Sub PhoneUISetup()
    End Sub

End Class