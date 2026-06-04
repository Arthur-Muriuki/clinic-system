Public Class Form1

    ' This creates a temporary "in-memory" table to hold our patient data
    Dim patientTable As New DataTable()

    ' This code runs automatically the second the app opens
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 1. Create the column headers for our data table
        patientTable.Columns.Add("Patient ID", GetType(String))
        patientTable.Columns.Add("Full Name", GetType(String))
        patientTable.Columns.Add("Phone Number", GetType(String))

        ' 2. Connect our DataGridView grid to this table
        dgvPatients.DataSource = patientTable
    End Sub

    ' This code runs when the "Save Record" button is clicked
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Validation: Check if the user left any text boxes empty
        If txtPatientID.Text = "" Or txtName.Text = "" Or txtPhone.Text = "" Then
            MessageBox.Show("Please fill in all fields before saving.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub ' Stop running the code if something is missing
        End If

        ' Add the text from the textboxes into a new row in our grid
        patientTable.Rows.Add(txtPatientID.Text, txtName.Text, txtPhone.Text)

        ' Pop up a nice success message
        MessageBox.Show("Patient Record Saved Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Clear the boxes so the receptionist can type the next patient
        ClearFields()
    End Sub

    ' This code runs when the "Clear Fields" button is clicked
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    ' This is a custom shortcut routine we built to wipe the textboxes clean
    Private Sub ClearFields()
        txtPatientID.Clear()
        txtName.Clear()
        txtPhone.Clear()
        txtPatientID.Focus() ' Puts the blinking typing cursor right back in the ID box
    End Sub
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ' This filters your grid automatically as you type!
        patientTable.DefaultView.RowFilter = String.Format("[Full Name] LIKE '%{0}%'", txtSearch.Text)
    End Sub
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged

    End Sub
End Class