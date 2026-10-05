Imports System.Diagnostics.Tracing

Public Class questionConfirmation

    ' Handles the form loading
    Private Sub questionConfirmation_Load(sender As Object, e As EventArgs) Handles MyBase.Load



        ' Ensures form is painted in memory before being displayed to the user
        Me.DoubleBuffered = True

        ' Paints the form's background
        AddHandler Me.Paint, AddressOf Form_Paint

        questionConfirmationUISetup()

        ' Paints the desired text onto the specified buttons
        ButtonText_Paint(btnConfirmAnswerYes, "Yes", Btn_Standardfontsize, Color.White, Nothing, True)
        ButtonText_Paint(btnConfirmAnswerNo, "No", Btn_Standardfontsize, Color.White, Nothing, True)
    End Sub






    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to react to button clicks
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub btnConfirmAnswerYes_Click(sender As Object, e As EventArgs) Handles btnConfirmAnswerYes.Click

        ' This variable tracks whether the user has confirmed their answer
        btnconfirmationYes = True

        ' Hides the form
        Hide()
    End Sub

    Private Sub btnConfirmAnswerNo_Click(sender As Object, e As EventArgs) Handles btnConfirmAnswerNo.Click

        ' This variable tracks whether the user has confirmed their answer
        btnconfirmationNo = True

        ' Hides the form
        Hide()
    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------





    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    ' Event Handlers to change the appearance of buttons when hovered over and when the mouse leaves them
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub btnConfirmAnswerYes_Enter(sender As Object, e As EventArgs) Handles btnConfirmAnswerYes.MouseEnter
        Cursor = Cursors.Hand
        btnConfirmAnswerYes.BackColor = Color.Green
    End Sub

    Private Sub btnConfirmAnswerYes_Leave(sender As Object, e As EventArgs) Handles btnConfirmAnswerYes.MouseLeave
        Cursor = Cursors.Default
        btnConfirmAnswerYes.BackColor = Color.Transparent
    End Sub

    Private Sub btnConfirmAnswerNo_Enter(sender As Object, e As EventArgs) Handles btnConfirmAnswerNo.MouseEnter
        Cursor = Cursors.Hand
        btnConfirmAnswerNo.BackColor = Color.Red
    End Sub

    Private Sub btnConfirmAnswerNo_Leave(sender As Object, e As EventArgs) Handles btnConfirmAnswerNo.MouseLeave
        Cursor = Cursors.Default
        btnConfirmAnswerNo.BackColor = Color.Transparent
    End Sub
    ' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    Sub questionConfirmationUISetup()

    End Sub

End Class