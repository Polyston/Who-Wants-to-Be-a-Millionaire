<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LeaderboardOptions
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
        Me.btnResetLeaderboard = New System.Windows.Forms.PictureBox()
        Me.btnReturn = New System.Windows.Forms.PictureBox()
        Me.btnSaveLeaderboard = New System.Windows.Forms.PictureBox()
        Me.btnLoadLeaderboard = New System.Windows.Forms.PictureBox()
        CType(Me.btnResetLeaderboard, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnReturn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSaveLeaderboard, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnLoadLeaderboard, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnResetLeaderboard
        '
        Me.btnResetLeaderboard.BackColor = System.Drawing.Color.Transparent
        Me.btnResetLeaderboard.Location = New System.Drawing.Point(0, 0)
        Me.btnResetLeaderboard.Name = "btnResetLeaderboard"
        Me.btnResetLeaderboard.Size = New System.Drawing.Size(800, 150)
        Me.btnResetLeaderboard.TabIndex = 0
        Me.btnResetLeaderboard.TabStop = False
        '
        'btnReturn
        '
        Me.btnReturn.BackColor = System.Drawing.Color.Transparent
        Me.btnReturn.Location = New System.Drawing.Point(0, 447)
        Me.btnReturn.Name = "btnReturn"
        Me.btnReturn.Size = New System.Drawing.Size(800, 150)
        Me.btnReturn.TabIndex = 1
        Me.btnReturn.TabStop = False
        '
        'btnSaveLeaderboard
        '
        Me.btnSaveLeaderboard.BackColor = System.Drawing.Color.Transparent
        Me.btnSaveLeaderboard.Location = New System.Drawing.Point(0, 149)
        Me.btnSaveLeaderboard.Name = "btnSaveLeaderboard"
        Me.btnSaveLeaderboard.Size = New System.Drawing.Size(800, 150)
        Me.btnSaveLeaderboard.TabIndex = 2
        Me.btnSaveLeaderboard.TabStop = False
        '
        'btnLoadLeaderboard
        '
        Me.btnLoadLeaderboard.BackColor = System.Drawing.Color.Transparent
        Me.btnLoadLeaderboard.Location = New System.Drawing.Point(0, 298)
        Me.btnLoadLeaderboard.Name = "btnLoadLeaderboard"
        Me.btnLoadLeaderboard.Size = New System.Drawing.Size(800, 150)
        Me.btnLoadLeaderboard.TabIndex = 3
        Me.btnLoadLeaderboard.TabStop = False
        '
        'LeaderboardOptions
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(799, 592)
        Me.Controls.Add(Me.btnLoadLeaderboard)
        Me.Controls.Add(Me.btnSaveLeaderboard)
        Me.Controls.Add(Me.btnReturn)
        Me.Controls.Add(Me.btnResetLeaderboard)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "LeaderboardOptions"
        Me.Text = "LeaderboardOptions"
        CType(Me.btnResetLeaderboard, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnReturn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSaveLeaderboard, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnLoadLeaderboard, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnResetLeaderboard As PictureBox
    Friend WithEvents btnReturn As PictureBox
    Friend WithEvents btnSaveLeaderboard As PictureBox
    Friend WithEvents btnLoadLeaderboard As PictureBox
End Class
