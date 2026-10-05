<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Finish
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
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnRetry = New System.Windows.Forms.PictureBox()
        Me.lblFinish = New System.Windows.Forms.Label()
        Me.lblMoneyEarned = New System.Windows.Forms.Label()
        Me.btnLeaderboard = New System.Windows.Forms.PictureBox()
        Me.btnReturnToMenu = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnRetry, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnLeaderboard, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnReturnToMenu, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Location = New System.Drawing.Point(789, 104)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(300, 300)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'btnRetry
        '
        Me.btnRetry.BackColor = System.Drawing.Color.Transparent
        Me.btnRetry.Location = New System.Drawing.Point(334, 833)
        Me.btnRetry.Name = "btnRetry"
        Me.btnRetry.Size = New System.Drawing.Size(1210, 80)
        Me.btnRetry.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnRetry.TabIndex = 2
        Me.btnRetry.TabStop = False
        '
        'lblFinish
        '
        Me.lblFinish.AutoSize = True
        Me.lblFinish.BackColor = System.Drawing.Color.Transparent
        Me.lblFinish.Font = New System.Drawing.Font("Segoe UI", 22.0!)
        Me.lblFinish.ForeColor = System.Drawing.Color.White
        Me.lblFinish.Location = New System.Drawing.Point(797, 500)
        Me.lblFinish.Name = "lblFinish"
        Me.lblFinish.Size = New System.Drawing.Size(314, 60)
        Me.lblFinish.TabIndex = 4
        Me.lblFinish.Text = "[Finishing Text]"
        '
        'lblMoneyEarned
        '
        Me.lblMoneyEarned.AutoSize = True
        Me.lblMoneyEarned.BackColor = System.Drawing.Color.Transparent
        Me.lblMoneyEarned.Font = New System.Drawing.Font("Segoe UI", 36.0!)
        Me.lblMoneyEarned.ForeColor = System.Drawing.Color.White
        Me.lblMoneyEarned.Location = New System.Drawing.Point(678, 613)
        Me.lblMoneyEarned.Name = "lblMoneyEarned"
        Me.lblMoneyEarned.Size = New System.Drawing.Size(544, 96)
        Me.lblMoneyEarned.TabIndex = 5
        Me.lblMoneyEarned.Text = "[Money Earned]"
        '
        'btnLeaderboard
        '
        Me.btnLeaderboard.BackColor = System.Drawing.Color.Transparent
        Me.btnLeaderboard.Location = New System.Drawing.Point(334, 929)
        Me.btnLeaderboard.Name = "btnLeaderboard"
        Me.btnLeaderboard.Size = New System.Drawing.Size(1210, 80)
        Me.btnLeaderboard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnLeaderboard.TabIndex = 6
        Me.btnLeaderboard.TabStop = False
        '
        'btnReturnToMenu
        '
        Me.btnReturnToMenu.BackColor = System.Drawing.Color.Transparent
        Me.btnReturnToMenu.Location = New System.Drawing.Point(334, 1025)
        Me.btnReturnToMenu.Name = "btnReturnToMenu"
        Me.btnReturnToMenu.Size = New System.Drawing.Size(1210, 80)
        Me.btnReturnToMenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnReturnToMenu.TabIndex = 7
        Me.btnReturnToMenu.TabStop = False
        '
        'Finish
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1856, 1188)
        Me.Controls.Add(Me.btnReturnToMenu)
        Me.Controls.Add(Me.btnLeaderboard)
        Me.Controls.Add(Me.lblMoneyEarned)
        Me.Controls.Add(Me.lblFinish)
        Me.Controls.Add(Me.btnRetry)
        Me.Controls.Add(Me.PictureBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Finish"
        Me.Text = "Finish"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnRetry, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnLeaderboard, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnReturnToMenu, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnRetry As PictureBox
    Friend WithEvents lblFinish As Label
    Friend WithEvents lblMoneyEarned As Label
    Friend WithEvents btnLeaderboard As PictureBox
    Friend WithEvents btnReturnToMenu As PictureBox
End Class
