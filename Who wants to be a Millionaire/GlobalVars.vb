Imports System.Xml

Module GlobalVars

    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' This section of variables stores important variables used throughout forms
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    ' Controls the font size of all buttons and question boxes in the form
    Public Btn_Standardfontsize = 13
    Public QuestionBox_fontsize = 16

    ' Stores whether a user has confirmed an answer or confirmed 'no'
    Public btnconfirmationYes As Boolean = False
    Public btnconfirmationNo As Boolean = False

    ' Stores the current level of difficulty the player is on
    Public levelOfMoney As Integer = 0

    ' Stores the username of the player
    Public Username As String

    ' Stores the different amounts of money which can be won
    Public moneyAmount() As Integer = {100, 200, 300, 500, 1000, 2000, 4000, 8000, 16000, 32000, 64000, 125000, 250000, 500000, 1000000}

    ' Stores the amount of money the user has accumulated 
    Public moneyEarned As Integer = 0

    ' Cancels the standard leaderboard data loaded after it is initially loaded when the user first enters the leaderboard form
    Public cancelLeaderboardStandardLoad = False

    ' Record structure for data relating to the questions
    Public Structure Question
        Dim questionID As Integer
        Dim Question As String
        Dim PhoneText As String
        Dim AudienceGraph As String
    End Structure

    ' Record structure for data relating to the answers
    Public Structure Answer
        Dim AnsID As Integer
        Dim Ans1 As String
        Dim Ans2 As String
        Dim Ans3 As String
        Dim Ans4 As String
        Dim CorrectAns As String
        Dim Money As String
        Dim questionID As Integer
    End Structure

    ' Declares an array of records that uses the Answer data structure
    Public questionsSelected(14) As Question
    Public answersSelected(14) As Answer

    ' Record structure for Players array 
    Public Structure Player
        Dim Name As String
        Dim moneyEarned As Integer
    End Structure

    ' Players array uses Player structure
    Public Players(9) As Player

    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' This section of variables stores the location of the programs dirpath and the file path of each component used in the program + related variables
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Extracts the directory path of the executable program and then changes the dirpath, to the visual studio file
    Public _DirPath As String

    'Other Resources
    Public logo = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Buttons", "Logo.png"))
    Public btnConnector = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Buttons", "btnConnect.png"))
    Public AudienceGraph = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Buttons", "AudienceGraph.png"))

    ' Button and QuestionBox Filepaths
    Public btn_Selected = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Buttons", "btnAnswerSelected.png"))
    Public btn_Standard = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Buttons", "btnAnswer.png"))
    Public btn_Correct = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Buttons", "btnAnswerCorrect.png"))
    Public btn_Removed = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Buttons", "btnAnswerRemoved.png"))
    Public QuestionBox = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Buttons", "questionBox.png"))

    Public lifeline5050 = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Buttons", "lifeline5050.png"))
    Public lifelineAudience = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Buttons", "lifelineaudience.png"))
    Public lifelinePAF = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Buttons", "lifelinePAF.png"))
    Public btn_Navigate = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Buttons", "btnNavigate.png"))

    ' Guide Images
    Public Start_Guide = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Guide", "Start_Guide.png"))
    Public Start_EnterUsername_Guide = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Guide", "Start_EnterUsername_Guide.png"))
    Public Game_Guide = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Guide", "Game_Guide.png"))
    Public Game_SelectAnswer_Guide = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Guide", "Game_SelectAnswer_Guide.png"))
    Public Game_CorrectAnswer_Guide = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Guide", "Game_CorrectAnswer_Guide.png"))
    Public Game_LevelOfMoney_Guide = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Guide", "Game_LevelOfMoney_Guide.png"))
    Public Lifeline5050_Guide = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Guide", "50-50_Guide.png"))
    Public AudienceGraph_Guide = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Guide", "AudienceGraph_Guide.png"))
    Public Phone_Guide = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Guide", "Phone_Guide.png"))
    Public Finish_Guide = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Guide", "Finish_Guide.png"))
    Public Leaderboard_Guide = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Guide", "Leaderboard_Guide.png"))
    Public LeaderboardOptions_Guide = Image.FromFile(System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Guide", "LeaderboardOptions_Guide.png"))

    ' Leaderboard Filepaths
    Public CSV_Filename As String
    Public initLeaderboardDir = System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Leaderboard_Data")
    Public standardLeaderboardCSVPath = System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Leaderboard_Data", "Leaderboard_Data.csv")

    ' Audio Filepaths 
    Public ProgramStartAudio = System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Soundtrack", "Main Theme.wav")
    Public GameBeginningAudio = System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Soundtrack", "lets play!.wav")
    Public CorrectAnswerAudio = System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Soundtrack", "Correct Answer.wav")
    Public WrongAnswerAudio = System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Soundtrack", "Wrong Answer.wav")
    Public WinAudio_100_to_1000 = System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Soundtrack", "100-1000.wav")
    Public WinAudio_2000_to_32000 = System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Soundtrack", "2000- 32000.wav")
    Public WinAudio_64000 = System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Soundtrack", "64000 music.wav")
    Public WinAudio_125000_to_250000 = System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Soundtrack", "125000-250000 music.wav")
    Public WinAudio_500000 = System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Soundtrack", "500000 music.wav")
    Public WinAudio_1000000 = System.IO.Path.Combine(DirPath, "Who wants to be a Millionaire", "Soundtrack", "1000000 music.wav")

    Public baseImage = btn_Standard

    ' Database Filepath
    Public Game_Database = System.IO.Path.Combine(DirPath, "Database", "Questions_Answers.mdb")

    ' Block of code ensures DirPath is initialised first prior to other variables
    Public ReadOnly Property DirPath As String
        Get
            If _DirPath Is Nothing Then
                _DirPath = System.IO.Directory.GetParent(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)).Parent.Parent.FullName
            End If
            Return _DirPath
        End Get
    End Property
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' This section of variables stores paint events for the program
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    Public Sub Form_Paint(form As Form, e As PaintEventArgs)

        ' The two colours for the gradient are defined
        Dim color1 As Color = Color.FromArgb(85, 0, 153)
        Dim color2 As Color = Color.FromArgb(0, 0, 204)

        ' A brush is created to draw the gradient with a linear vertical gradient
        Using gradientBrush As New Drawing2D.LinearGradientBrush(form.ClientRectangle, color1, color2, Drawing2D.LinearGradientMode.Vertical)

            ' The form is filled with the gradient
            e.Graphics.FillRectangle(gradientBrush, form.ClientRectangle)

        End Using

    End Sub

    Public Sub ButtonText_Paint(pictureBox As PictureBox, text As String, fontSize As Single, fontColour As Color, bImage As Image, Optional ByVal createBlankBitmap As Boolean = True)

        ' A new bitmap is created with the same dimension as the passed picturebox
        Dim newBitmap As New Bitmap(pictureBox.Width, pictureBox.Height, Imaging.PixelFormat.Format32bppArgb)

        ' A graphics object is created from the new bitmap
        Using g As Graphics = Graphics.FromImage(newBitmap)

            ' Ensures newly created bitmap is clear
            g.Clear(Color.Transparent)

            ' If the base image is not nothing, it is drawn onto the bitmap
            If bImage IsNot Nothing Then
                g.DrawImage(bImage, 0, 0, pictureBox.Width, pictureBox.Height)
            End If

            ' The font and brush for drawing the text is set up
            Dim font As New Font("Arial", fontSize, FontStyle.Regular)
            Dim brush As New SolidBrush(fontColour)

            'Size of the text before drawing is measured
            Dim textSize As SizeF = g.MeasureString(text, font)

            ' X and Y positions to centre the text
            Dim textX As Integer = (pictureBox.Width - textSize.Width) / 2
            Dim textY As Integer = (pictureBox.Height - textSize.Height) / 2

            ' Draw the text on the bitmap in it's centre
            g.DrawString(text, font, brush, textX, textY)
        End Using

        ' The bitmap is set as the image of the picturebox passed into the sub
        pictureBox.Image = newBitmap

    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' This section stores subprocedures related to the Leaderboard and LeaderboardOptions forms
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    ' Bubble sort algorithm is used to sort data inside the Players array of records from greatest to lowest
    Public Sub sortData(ByRef pd() As Player)

        ' Measures the number of swaps made with adjacent elements in the array
        Dim swaps As Integer = 1

        ' Continues to execute inside block of code until the entire array can be traversed without swapping any elements
        While swaps > 0

            ' Sets swaps to 0 in every new iteration of the loop
            swaps = 0

            ' Ensures entire array is traversed
            For counter = 0 To pd.Length - 2

                ' If the current element has a lower score then the next elemnt, the block of code is executed and a swap is made
                If pd(counter).moneyEarned < pd(counter + 1).moneyEarned Then

                    ' Stores the current element's data 
                    Dim temp = pd(counter).moneyEarned
                    Dim tempName = pd(counter).Name

                    ' The current element's data is replaced with the data in the next element
                    pd(counter).moneyEarned = pd(counter + 1).moneyEarned
                    pd(counter).Name = pd(counter + 1).Name

                    ' The data in the next element is replaced with the data in the temp variables
                    pd(counter + 1).moneyEarned = temp
                    pd(counter + 1).Name = tempName

                    ' Increments the swaps variable
                    swaps = swaps + 1

                End If

            Next

        End While

    End Sub


    ' Reads data from the provided CSV file and uploads it to the Players array of records
    Public Sub getData(ByRef pd() As Player, ByVal File As String)

        ' Tracks the row data is being read from
        Dim count As Integer = 0

        ' Statement ensures CSV file is properly disposed after use
        Using datafile As New Microsoft.VisualBasic.FileIO.TextFieldParser(File)

            ' Ensures fields are seperated by a specific character
            datafile.TextFieldType = FileIO.FieldType.Delimited

            ' Ensures fields are seperated by ','
            datafile.SetDelimiters(",")

            ' Stores fields from one line of the CSV file
            Dim currentrow As String()

            ' Block of code continually executes until the end of the CSV file is reached
            While Not datafile.EndOfData

                ' Reads the next line from the file and splits the fields
                currentrow = datafile.ReadFields

                ' Data from currentrow is assigned to the pd() array of records
                pd(count).Name = currentrow(0)
                pd(count).moneyEarned = Int(currentrow(1))

                ' Signifies the program should retrieve data from the next line in the CSV file
                count += 1
            End While

            ' Closes the CSV file after use
            datafile.Close()

        End Using

    End Sub

    ' Paints data to each cell in the leaderboard inside the leaderboard form
    Public Sub uploadDataToLeaderboard(ByRef pd() As Player, form As Form)

        For i As Integer = 0 To pd.Length - 1

            ' Variables store the current picturebox being operated upon based on the loop iteration
            Dim rankBox As PictureBox = form.Controls("picRank" & i + 1)
            Dim winnerBox As PictureBox = form.Controls("picWinner" & i + 1)
            Dim moneyBox As PictureBox = form.Controls("picMoneyWon" & i + 1)

            ' Text is painted to each picturebox if they exist i.e. their form has loaded
            If rankBox IsNot Nothing AndAlso winnerBox IsNot Nothing AndAlso moneyBox IsNot Nothing Then
                ButtonText_Paint(rankBox, i + 1 & ".", 8, Color.White, Nothing, True)
                ButtonText_Paint(winnerBox, pd(i).Name, 8, Color.White, Nothing, True)
                ButtonText_Paint(moneyBox, "£" & pd(i).moneyEarned, 8, Color.White, Nothing, True)
            End If
        Next

    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

End Module
