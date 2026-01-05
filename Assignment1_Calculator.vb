Public Class Form1
    ' Variables to store numbers and operation
    Dim firstNum As Double
    Dim secondNum As Double
    Dim operation As String
    Dim result As Double

    ' Number button click events
    Private Sub btnNumber_Click(sender As Object, e As EventArgs) Handles btn0.Click, btn1.Click, btn2.Click, btn3.Click, btn4.Click, btn5.Click, btn6.Click, btn7.Click, btn8.Click, btn9.Click, btnDot.Click
        Dim btn As Button = CType(sender, Button)
        
        ' Support for decimal point
        If btn.Text = "." And txtDisplay.Text.Contains(".") Then Return
        
        ' Clear initial zero or use button text
        If txtDisplay.Text = "0" Then
            txtDisplay.Text = btn.Text
        Else
            txtDisplay.Text &= btn.Text
        End If
    End Sub

    ' Operator button click events
    Private Sub btnOperator_Click(sender As Object, e As EventArgs) Handles btnAdd.Click, btnSub.Click, btnMul.Click, btnDiv.Click
        Try
            Dim btn As Button = CType(sender, Button)
            firstNum = Double.Parse(txtDisplay.Text)
            operation = btn.Text
            txtDisplay.Text = "0"
            lblHistory.Text = firstNum & " " & operation
        Catch ex As Exception
            MessageBox.Show("Invalid Input", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Calculate Result
    Private Sub btnEqual_Click(sender As Object, e As EventArgs) Handles btnEqual.Click
        Try
            secondNum = Double.Parse(txtDisplay.Text)
            
            Select Case operation
                Case "+"
                    result = firstNum + secondNum
                Case "-"
                    result = firstNum - secondNum
                Case "*"
                    result = firstNum * secondNum
                Case "/"
                    If secondNum = 0 Then
                        Throw New DivideByZeroException("Cannot divide by zero")
                    End If
                    result = firstNum / secondNum
            End Select

            txtDisplay.Text = result.ToString()
            lblHistory.Text = ""
        Catch ex As DivideByZeroException
            MessageBox.Show(ex.Message, "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtDisplay.Text = "0"
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtDisplay.Text = "0"
        End Try
    End Sub

    ' Clear display
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtDisplay.Text = "0"
        lblHistory.Text = ""
        firstNum = 0
        secondNum = 0
        operation = ""
    End Sub

End Class
