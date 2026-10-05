Imports System.Drawing

Public Class Audience
    ' Global variables
    Dim audienceValues(4) As Integer



    ' Handles the form loading
    Private Sub Audience_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Ensures form is painted in memory before being displayed to the user
        Me.DoubleBuffered = True

        ' Ensures the labels displaying the percentages have a light blue background
        Me.BackColor = Color.FromArgb(19, 133, 255)

        AudienceUISetup()

        AudienceGraph.Image = GlobalVars.AudienceGraph

        ' Used to produce a random percentage for the graphs
        Dim rnd As New Random()

        ' Stores the percentages for each graph
        Dim Percentage_Distribution(3) As Integer

        ' Stores the index for the correct answer and the remaining indices for the incorrect answers
        Dim correctAnswerIndex = 0
        Dim wrongIndexes(2) As Integer

        ' Stores the percentage of votes for the correct answer and the percentage that remains
        Dim Correct_Percentage As Integer
        Dim Remaining_Percentage As Integer

        ' Used for storing the incorrect indices
        Dim counter As Integer = 0

        ' Determines the index of the correct answer
        If answersSelected(levelOfMoney).Ans1 = answersSelected(levelOfMoney).CorrectAns Then
            correctAnswerIndex = 0
        ElseIf answersSelected(levelOfMoney).Ans2 = answersSelected(levelOfMoney).CorrectAns Then
            correctAnswerIndex = 1
        ElseIf answersSelected(levelOfMoney).Ans3 = answersSelected(levelOfMoney).CorrectAns Then
            correctAnswerIndex = 2
        ElseIf answersSelected(levelOfMoney).Ans4 = answersSelected(levelOfMoney).CorrectAns Then
            correctAnswerIndex = 3
        End If


        ' Determines the likelihood of the majority voting for the correct answer based on the difficulty of the current question
        Select Case levelOfMoney
            Case 0 To 4
                Correct_Percentage = rnd.Next(90, 101)
            Case 5 To 9
                Correct_Percentage = rnd.Next(70, 91)
            Case 10 To 14
                Correct_Percentage = rnd.Next(40, 71)
        End Select

        ' Stores the correct percentage in it's respective index and calculates the remaining percentage
        Percentage_Distribution(correctAnswerIndex) = Correct_Percentage
        Remaining_Percentage = 100 - Correct_Percentage

        ' Stores the remainng indices of the incorrect answers
        For i = 0 To 3
            If i <> correctAnswerIndex Then
                wrongIndexes(counter) = i
                counter += 1
            End If
        Next

        'Calculates a random percentage for the first incorrect answer and the remaining percentage after that
        Percentage_Distribution(wrongIndexes(0)) = rnd.Next(0, Remaining_Percentage + 1)
        Remaining_Percentage -= Percentage_Distribution(wrongIndexes(0))

        'Calculates a random percentage for the second incorrect answer and the remaining percentage after that
        Percentage_Distribution(wrongIndexes(1)) = rnd.Next(0, Remaining_Percentage + 1)
        Remaining_Percentage -= Percentage_Distribution(wrongIndexes(1))

        ' Assigns the remaining percentage to the final incorrect answer
        Percentage_Distribution(wrongIndexes(2)) = Remaining_Percentage

        ' Calls the DrawAudienceGraph subprocedure which will draw the bars onto the Audience graph
        DrawAudienceGraph(AudienceGraph, Percentage_Distribution)


    End Sub





    ' Assigns percentages for each bar in the chart and then calls the BarGraph_Paint subprocedure to paint the bars
    Private Sub DrawAudienceGraph(target As PictureBox, percentages() As Integer)
        audienceValues = percentages
        AddHandler AudienceGraph.Paint, AddressOf BarGraph_Paint
    End Sub





    ' Paints the bars onto the bar chart using given percentages for their height
    Private Sub BarGraph_Paint(sender As Object, e As PaintEventArgs) Handles AudienceGraph.Paint

        ' A graphics object is created
        Dim g As Graphics = e.Graphics

        ' Ensures bars are scaled to the size of the form
        Dim scalingFactor As Decimal = 3.7

        ' Determines the width of the bars
        Dim barWidth As Integer = 50

        ' Stores the coordinates for the base of the first bar
        Dim baseX As Integer = 95
        Dim baseY As Integer = AudienceGraph.Height - 59

        ' The space between bars in pixels
        Dim spacing As Integer = 92

        ' The brush for drawing the text is set up
        Dim brush As Brush = New SolidBrush(Color.FromArgb(128, 128, 128))

        ' Ensures bar is painted for each answer
        For i As Integer = 0 To audienceValues.Length - 1

            ' Calculates the height of the bars scaled to the form
            Dim height As Integer = CInt(audienceValues(i) * scalingFactor)

            ' The bar is painted with a brush onto the form
            g.FillRectangle(brush, baseX + i * spacing, baseY - height, barWidth, height)

            ' Assigns percentages to labels based on the current iteration of the fixed loop
            If i = 0 Then
                lblA.Text = Str(audienceValues(i)) + "%"
            ElseIf i = 1 Then
                lblB.Text = Str(audienceValues(i)) + "%"
            ElseIf i = 2 Then
                lblC.Text = Str(audienceValues(i)) + "%"
            ElseIf i = 3 Then
                lblD.Text = Str(audienceValues(i)) + "%"
            End If

        Next

    End Sub

    Sub AudienceUISetup()
    End Sub
End Class