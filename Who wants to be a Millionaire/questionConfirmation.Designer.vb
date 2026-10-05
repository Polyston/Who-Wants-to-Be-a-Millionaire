<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class questionConfirmation
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblConfirmAnswer = New System.Windows.Forms.Label()
        Me.btnConfirmAnswerNo = New System.Windows.Forms.PictureBox()
        Me.btnConfirmAnswerYes = New System.Windows.Forms.PictureBox()
        CType(Me.btnConfirmAnswerNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnConfirmAnswerYes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblConfirmAnswer
        '
        Me.lblConfirmAnswer.BackColor = System.Drawing.Color.Transparent
        Me.lblConfirmAnswer.Font = New System.Drawing.Font("Segoe UI", 13.0!)
        Me.lblConfirmAnswer.ForeColor = System.Drawing.Color.White
        Me.lblConfirmAnswer.Location = New System.Drawing.Point(-5, 6)
        Me.lblConfirmAnswer.Name = "lblConfirmAnswer"
        Me.lblConfirmAnswer.Size = New System.Drawing.Size(310, 36)
        Me.lblConfirmAnswer.TabIndex = 0
        Me.lblConfirmAnswer.Text = "Is this your final answer?"
        '
        'btnConfirmAnswerNo
        '
        Me.btnConfirmAnswerNo.BackColor = System.Drawing.Color.Transparent
        Me.btnConfirmAnswerNo.Location = New System.Drawing.Point(149, 44)
        Me.btnConfirmAnswerNo.Name = "btnConfirmAnswerNo"
        Me.btnConfirmAnswerNo.Size = New System.Drawing.Size(150, 177)
        Me.btnConfirmAnswerNo.TabIndex = 1
        Me.btnConfirmAnswerNo.TabStop = False
        '
        'btnConfirmAnswerYes
        '
        Me.btnConfirmAnswerYes.BackColor = System.Drawing.Color.Transparent
        Me.btnConfirmAnswerYes.Location = New System.Drawing.Point(0, 44)
        Me.btnConfirmAnswerYes.Name = "btnConfirmAnswerYes"
        Me.btnConfirmAnswerYes.Size = New System.Drawing.Size(150, 177)
        Me.btnConfirmAnswerYes.TabIndex = 2
        Me.btnConfirmAnswerYes.TabStop = False
        '
        'questionConfirmation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(296, 220)
        Me.Controls.Add(Me.btnConfirmAnswerYes)
        Me.Controls.Add(Me.btnConfirmAnswerNo)
        Me.Controls.Add(Me.lblConfirmAnswer)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "questionConfirmation"
        Me.Text = "questionConfirmation"
        CType(Me.btnConfirmAnswerNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnConfirmAnswerYes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblConfirmAnswer As Label
    Friend WithEvents btnConfirmAnswerNo As PictureBox
    Friend WithEvents btnConfirmAnswerYes As PictureBox
End Class
