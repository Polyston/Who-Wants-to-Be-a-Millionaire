<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Phone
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
        Me.txtPhoneAns = New System.Windows.Forms.RichTextBox()
        Me.imgPhone = New System.Windows.Forms.PictureBox()
        Me.btnPhoneReturn = New System.Windows.Forms.PictureBox()
        CType(Me.imgPhone, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnPhoneReturn, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtPhoneAns
        '
        Me.txtPhoneAns.Location = New System.Drawing.Point(248, 243)
        Me.txtPhoneAns.Name = "txtPhoneAns"
        Me.txtPhoneAns.Size = New System.Drawing.Size(2018, 810)
        Me.txtPhoneAns.TabIndex = 0
        Me.txtPhoneAns.Text = ""
        '
        'imgPhone
        '
        Me.imgPhone.BackColor = System.Drawing.Color.Transparent
        Me.imgPhone.Location = New System.Drawing.Point(1085, 27)
        Me.imgPhone.Name = "imgPhone"
        Me.imgPhone.Size = New System.Drawing.Size(283, 87)
        Me.imgPhone.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.imgPhone.TabIndex = 1
        Me.imgPhone.TabStop = False
        '
        'btnPhoneReturn
        '
        Me.btnPhoneReturn.BackColor = System.Drawing.Color.Transparent
        Me.btnPhoneReturn.Location = New System.Drawing.Point(248, 1106)
        Me.btnPhoneReturn.Name = "btnPhoneReturn"
        Me.btnPhoneReturn.Size = New System.Drawing.Size(2018, 101)
        Me.btnPhoneReturn.TabIndex = 2
        Me.btnPhoneReturn.TabStop = False
        '
        'Phone
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(2467, 1266)
        Me.Controls.Add(Me.btnPhoneReturn)
        Me.Controls.Add(Me.imgPhone)
        Me.Controls.Add(Me.txtPhoneAns)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Phone"
        Me.Text = "Phone"
        CType(Me.imgPhone, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnPhoneReturn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents txtPhoneAns As RichTextBox
    Friend WithEvents imgPhone As PictureBox
    Friend WithEvents btnPhoneReturn As PictureBox
End Class
