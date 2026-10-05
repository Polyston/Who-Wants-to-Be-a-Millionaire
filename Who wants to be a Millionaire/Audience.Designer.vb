<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Audience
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
        Me.lblD = New System.Windows.Forms.Label()
        Me.lblB = New System.Windows.Forms.Label()
        Me.lblC = New System.Windows.Forms.Label()
        Me.lblA = New System.Windows.Forms.Label()
        Me.AudienceGraph = New System.Windows.Forms.PictureBox()
        CType(Me.AudienceGraph, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblD
        '
        Me.lblD.AutoSize = True
        Me.lblD.BackColor = System.Drawing.SystemColors.Highlight
        Me.lblD.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.lblD.ForeColor = System.Drawing.Color.Black
        Me.lblD.Location = New System.Drawing.Point(560, 37)
        Me.lblD.Name = "lblD"
        Me.lblD.Size = New System.Drawing.Size(83, 32)
        Me.lblD.TabIndex = 3
        Me.lblD.Text = "Label4"
        '
        'lblB
        '
        Me.lblB.AutoSize = True
        Me.lblB.BackColor = System.Drawing.SystemColors.Highlight
        Me.lblB.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.lblB.ForeColor = System.Drawing.Color.Black
        Me.lblB.Location = New System.Drawing.Point(280, 37)
        Me.lblB.Name = "lblB"
        Me.lblB.Size = New System.Drawing.Size(83, 32)
        Me.lblB.TabIndex = 1
        Me.lblB.Text = "Label2"
        '
        'lblC
        '
        Me.lblC.AutoSize = True
        Me.lblC.BackColor = System.Drawing.SystemColors.Highlight
        Me.lblC.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.lblC.ForeColor = System.Drawing.Color.Black
        Me.lblC.Location = New System.Drawing.Point(422, 37)
        Me.lblC.Name = "lblC"
        Me.lblC.Size = New System.Drawing.Size(83, 32)
        Me.lblC.TabIndex = 2
        Me.lblC.Text = "Label3"
        '
        'lblA
        '
        Me.lblA.AutoSize = True
        Me.lblA.BackColor = System.Drawing.SystemColors.Highlight
        Me.lblA.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.lblA.ForeColor = System.Drawing.Color.Black
        Me.lblA.Location = New System.Drawing.Point(138, 37)
        Me.lblA.Name = "lblA"
        Me.lblA.Size = New System.Drawing.Size(83, 32)
        Me.lblA.TabIndex = 0
        Me.lblA.Text = "Label1"
        '
        'AudienceGraph
        '
        Me.AudienceGraph.BackColor = System.Drawing.Color.Transparent
        Me.AudienceGraph.Location = New System.Drawing.Point(-1, -1)
        Me.AudienceGraph.Name = "AudienceGraph"
        Me.AudienceGraph.Size = New System.Drawing.Size(784, 747)
        Me.AudienceGraph.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.AudienceGraph.TabIndex = 4
        Me.AudienceGraph.TabStop = False
        '
        'Audience
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(784, 747)
        Me.Controls.Add(Me.lblD)
        Me.Controls.Add(Me.lblC)
        Me.Controls.Add(Me.lblB)
        Me.Controls.Add(Me.lblA)
        Me.Controls.Add(Me.AudienceGraph)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Audience"
        Me.Text = "Audience"
        CType(Me.AudienceGraph, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblD As Label
    Friend WithEvents lblB As Label
    Friend WithEvents lblC As Label
    Friend WithEvents lblA As Label
    Friend WithEvents AudienceGraph As PictureBox
End Class
