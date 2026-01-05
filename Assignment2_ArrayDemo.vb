Module ArrayDemo
    Sub Main()
        ' 1. Declare and Initialize an Array
        Dim numbers As Integer() = {45, 12, 89, 23, 7, 56, 31}
        
        Console.WriteLine("VB.NET Array Class Demonstration")
        Console.WriteLine("--------------------------------")
        Console.WriteLine("Initial Array:")
        PrintArray(numbers)

        ' 2. Length Property
        Console.WriteLine(vbCrLf & "1. Array Length:")
        Console.WriteLine("The length of the array is: " & numbers.Length)

        ' 3. Array.Sort Method
        Console.WriteLine(vbCrLf & "2. Sorting the Array (Array.Sort):")
        Array.Sort(numbers)
        PrintArray(numbers)

        ' 4. Array.Reverse Method
        Console.WriteLine(vbCrLf & "3. Reversing the Array (Array.Reverse):")
        Array.Reverse(numbers)
        PrintArray(numbers)

        ' 5. Array.BinarySearch Method
        Console.WriteLine(vbCrLf & "4. Searching for a value (Array.BinarySearch):")
        ' Note: BinarySearch requires the array to be sorted
        Array.Sort(numbers)
        Dim searchValue As Integer = 23
        Dim index As Integer = Array.BinarySearch(numbers, searchValue)
        If index >= 0 Then
            Console.WriteLine("Value " & searchValue & " found at index: " & index)
        Else
            Console.WriteLine("Value " & searchValue & " not found.")
        End If

        ' 6. Array.Copy Method
        Console.WriteLine(vbCrLf & "5. Copying the Array (Array.Copy):")
        Dim copyArray(numbers.Length - 1) As Integer
        Array.Copy(numbers, copyArray, numbers.Length)
        Console.WriteLine("Copied Array Content:")
        PrintArray(copyArray)

        Console.WriteLine(vbCrLf & "End of Demonstration. Press any key to exit...")
        Console.ReadKey()
    End Sub

    ' Helper method to print array contents
    Sub PrintArray(ByVal arr As Integer())
        For Each item In arr
            Console.Write(item & " ")
        Next
        Console.WriteLine()
    End Sub
End Module
