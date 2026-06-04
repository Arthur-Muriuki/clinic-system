<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtPatientID = New TextBox()
        txtName = New TextBox()
        txtPhone = New TextBox()
        btnSave = New Button()
        btnClear = New Button()
        dgvPatients = New DataGridView()
        Label5 = New Label()
        txtSearch = New TextBox()
        CType(dgvPatients, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(5, 6)
        Label1.Name = "Label1"
        Label1.Size = New Size(210, 25)
        Label1.TabIndex = 0
        Label1.Text = "Clinic Patient Registration"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(5, 31)
        Label2.Name = "Label2"
        Label2.Size = New Size(92, 25)
        Label2.TabIndex = 1
        Label2.Text = "Patient ID:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(5, 56)
        Label3.Name = "Label3"
        Label3.Size = New Size(95, 25)
        Label3.TabIndex = 2
        Label3.Text = "Full Name:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(5, 81)
        Label4.Name = "Label4"
        Label4.Size = New Size(136, 25)
        Label4.TabIndex = 3
        Label4.Text = "Phone Number:"
        ' 
        ' txtPatientID
        ' 
        txtPatientID.Location = New Point(169, 28)
        txtPatientID.Name = "txtPatientID"
        txtPatientID.Size = New Size(150, 31)
        txtPatientID.TabIndex = 4
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(169, 53)
        txtName.Name = "txtName"
        txtName.Size = New Size(150, 31)
        txtName.TabIndex = 5
        ' 
        ' txtPhone
        ' 
        txtPhone.Location = New Point(169, 81)
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(150, 31)
        txtPhone.TabIndex = 6
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(169, 108)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(112, 34)
        btnSave.TabIndex = 7
        btnSave.Text = "Save Record"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(169, 138)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(112, 34)
        btnClear.TabIndex = 8
        btnClear.Text = "Clear Fields"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' dgvPatients
        ' 
        dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPatients.Location = New Point(325, 37)
        dgvPatients.Name = "dgvPatients"
        dgvPatients.RowHeadersWidth = 62
        dgvPatients.Size = New Size(475, 413)
        dgvPatients.TabIndex = 9
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(325, 6)
        Label5.Name = "Label5"
        Label5.Size = New Size(68, 25)
        Label5.TabIndex = 10
        Label5.Text = "Search:"
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(399, 3)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(150, 31)
        txtSearch.TabIndex = 11
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(txtSearch)
        Controls.Add(Label5)
        Controls.Add(dgvPatients)
        Controls.Add(btnClear)
        Controls.Add(btnSave)
        Controls.Add(txtPhone)
        Controls.Add(txtName)
        Controls.Add(txtPatientID)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(dgvPatients, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPatientID As TextBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents dgvPatients As DataGridView
    Friend WithEvents Label5 As Label
    Friend WithEvents txtSearch As TextBox

End Class
