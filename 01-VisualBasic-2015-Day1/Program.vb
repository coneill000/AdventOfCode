Imports System.IO

Module Program
    Sub Main()

        Dim instructionFile As String = "C:\Users\monei\source\repos\AoC_2015_Day1\AoC_2015_Day1\input.txt"
        Dim instructionText As String = File.ReadAllText(instructionFile)
        Console.WriteLine(instructionText)

        Dim openParenthesisCount As Integer = 0
        Dim closeParenthesisCount As Integer = 0
        Dim characterPosition As Integer = 0
        Dim currentFloor As Integer
        Dim isFirstBasement = False

        For Each c As Char In instructionText
            If c = "(" Then
                openParenthesisCount += 1
            ElseIf c = ")" Then
                closeParenthesisCount += 1
            Else
                Console.WriteLine("Not a valid instruction")
            End If
            If isFirstBasement = False Then
                currentFloor = openParenthesisCount - closeParenthesisCount
                characterPosition += 1
                If currentFloor = -1 Then
                    Console.WriteLine("Santa first encountered the basement at character " & characterPosition)
                    isFirstBasement = True
                End If
            End If
        Next

        Dim floorNumber As Integer = openParenthesisCount - closeParenthesisCount

        Console.WriteLine("The correct floor is " & floorNumber)

    End Sub

End Module