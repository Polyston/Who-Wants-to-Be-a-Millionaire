<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HowToPlay
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblTitle2 = New System.Windows.Forms.Label()
        Me.picGuide = New System.Windows.Forms.PictureBox()
        Me.navigateBackwards = New System.Windows.Forms.PictureBox()
        Me.navigateForwards = New System.Windows.Forms.PictureBox()
        Me.lblTextArea1 = New System.Windows.Forms.Label()
        Me.lblTextArea2 = New System.Windows.Forms.Label()
        CType(Me.picGuide, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.navigateBackwards, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.navigateForwards, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 20.0!)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(1155, 19)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(713, 54)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Label1"
        '
        'lblTitle2
        '
        Me.lblTitle2.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle2.Font = New System.Drawing.Font("Segoe UI", 20.0!)
        Me.lblTitle2.ForeColor = System.Drawing.Color.White
        Me.lblTitle2.Location = New System.Drawing.Point(1155, 375)
        Me.lblTitle2.Name = "lblTitle2"
        Me.lblTitle2.Size = New System.Drawing.Size(713, 54)
        Me.lblTitle2.TabIndex = 1
        Me.lblTitle2.Text = "Label1"
        '
        'picGuide
        '
        Me.picGuide.BackColor = System.Drawing.Color.Transparent
        Me.picGuide.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picGuide.Location = New System.Drawing.Point(12, 19)
        Me.picGuide.Name = "picGuide"
        Me.picGuide.Size = New System.Drawing.Size(1125, 811)
        Me.picGuide.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picGuide.TabIndex = 2
        Me.picGuide.TabStop = False
        '
        'navigateBackwards
        '
        Me.navigateBackwards.BackColor = System.Drawing.Color.Transparent
        Me.navigateBackwards.Location = New System.Drawing.Point(778, 837)
        Me.navigateBackwards.Name = "navigateBackwards"
        Me.navigateBackwards.Size = New System.Drawing.Size(167, 159)
        Me.navigateBackwards.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.navigateBackwards.TabIndex = 3
        Me.navigateBackwards.TabStop = False
        '
        'navigateForwards
        '
        Me.navigateForwards.BackColor = System.Drawing.Color.Transparent
        Me.navigateForwards.Location = New System.Drawing.Point(958, 837)
        Me.navigateForwards.Name = "navigateForwards"
        Me.navigateForwards.Size = New System.Drawing.Size(167, 159)
        Me.navigateForwards.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.navigateForwards.TabIndex = 4
        Me.navigateForwards.TabStop = False
        '
        'lblTextArea1
        '
        Me.lblTextArea1.BackColor = System.Drawing.Color.Transparent
        Me.lblTextArea1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTextArea1.Font = New System.Drawing.Font("Segoe UI", 14.0!)
        Me.lblTextArea1.ForeColor = System.Drawing.Color.White
        Me.lblTextArea1.Location = New System.Drawing.Point(1155, 77)
        Me.lblTextArea1.Name = "lblTextArea1"
        Me.lblTextArea1.Size = New System.Drawing.Size(713, 294)
        Me.lblTextArea1.TabIndex = 5
        Me.lblTextArea1.Text = "Label1"
        '
        'lblTextArea2
        '
        Me.lblTextArea2.BackColor = System.Drawing.Color.Transparent
        Me.lblTextArea2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTextArea2.Font = New System.Drawing.Font("Segoe UI", 14.0!)
        Me.lblTextArea2.ForeColor = System.Drawing.Color.White
        Me.lblTextArea2.Location = New System.Drawing.Point(1155, 434)
        Me.lblTextArea2.Name = "lblTextArea2"
        Me.lblTextArea2.Size = New System.Drawing.Size(713, 396)
        Me.lblTextArea2.TabIndex = 6
        Me.lblTextArea2.Text = "Label2"
        '
        'HowToPlay
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1880, 1005)
        Me.Controls.Add(Me.lblTextArea2)
        Me.Controls.Add(Me.lblTextArea1)
        Me.Controls.Add(Me.navigateForwards)
        Me.Controls.Add(Me.navigateBackwards)
        Me.Controls.Add(Me.picGuide)
        Me.Controls.Add(Me.lblTitle2)
        Me.Controls.Add(Me.lblTitle)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "HowToPlay"
        Me.Text = "HowToPlay"
        CType(Me.picGuide, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.navigateBackwards, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.navigateForwards, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblTitle2 As Label
    Friend WithEvents picGuide As PictureBox
    Friend WithEvents navigateBackwards As PictureBox
    Friend WithEvents navigateForwards As PictureBox
    Friend WithEvents lblTextArea1 As Label
    Friend WithEvents lblTextArea2 As Label
End Class
