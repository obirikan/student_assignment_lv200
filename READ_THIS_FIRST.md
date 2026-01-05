#  Final Step-by-Step Guide for VB.NET Assignment

Follow these instructions **exactly** as written. Do not skip any steps. This guide will help you finish both Assignment 1 and Assignment 2 and prepare your final document for submission.

---

## Assignment 1: Simple Calculator

### Part A: Creating the Project
1. Open **Visual Studio**.
2. Click **Create a new project**.
3. In the search box at the top, type `Windows Forms App (.NET Framework)`.
4. Click on the one that clearly says **Visual Basic** and **(.NET Framework)**. 
5. Click **Next**.
6. Name the project `MyCalculator`. Click **Create**.

### Part B: Designing the Screen (The UI)
1. On the left side of your screen, look for **Toolbox**. If you don't see it, go to the top menu: `View > Toolbox`.
2. Drag and drop these items onto your blank window:
    *   **1 TextBox**: In the "Properties" (right side), change its `(Name)` to `txtDisplay`.
    *   **1 Label**: Change its `(Name)` to `lblHistory`.
    *   **16 Buttons**: Change their `(Text)` values to `0, 1, 2, 3, 4, 5, 6, 7, 8, 9, ., +, -, *, /, =, C`.
3. **CRITICAL STEP**: You must change the `(Name)` of each button in the Properties window to match my code exactly:
    *   Numbers: `btn0`, `btn1`, `btn2`, ... up to `btn9`.
    *   The dot: `btnDot`.
    *   Operators: `btnAdd`, `btnSub`, `btnMul`, `btnDiv`.
    *   Equal: `btnEqual`.
    *   Clear: `btnClear`.

### Part C: Adding the Code
1. Double-click **any button** on your form. This will open a new tab called `Form1.vb`.
2. Delete **EVERYTHING** you see in that file.
3. Open my file: [Assignment1_Calculator.vb](file:///Users/mac/ami/Assignment1_Calculator.vb).
4. Select all the text (Ctrl + A), Copy it (Ctrl + C), and Paste it into Visual Studio (Ctrl + V).

### Part D: Running and Screenshots
1. Press the **Green Play Button** (Start) at the top.
2. Type `10 + 5 =`. You should see `15`.
3. **Capture a screenshot** of this and save it.
4. Press `C` to clear.
5. Type `10 / 0 =`. An error message should pop up.
6. **Capture a screenshot** of this error message and save it.

---

## Assignment 2: Array Class Demonstration

### Part A: Creating the Project
1. In Visual Studio, go to `File > New > Project`.
2. Search for `Console App (.NET Framework)`.
3. Make sure it says **Visual Basic**. Click **Next**.
4. Name it `ArrayDemo`. Click **Create**.

### Part B: Adding the Code
1. You will see a file named `Module1.vb`.
2. Delete everything inside it.
3. Open my file: [Assignment2_ArrayDemo.vb](file:///Users/mac/ami/Assignment2_ArrayDemo.vb).
4. Select all (Ctrl + A), Copy (Ctrl + C), and Paste it into Visual Studio (Ctrl + V).

### Part C: Running and Screenshots
1. Press the **Green Play Button** (Start).
2. A black screen (Command Prompt) will pop up showing the array results.
3. **Capture a screenshot** of this black screen showing all the steps.

---

## Preparing the Final Submission (The PDF)

1. Open a new **Microsoft Word** document.
2. At the top, type your **Name**, **Index Number**, and **Course (DIT Level 200)**.
3. Create a heading: `ASSIGNMENT 1: SIMPLE CALCULATOR`.
    *   Paste the source code from [Assignment1_Calculator.vb](file:///Users/mac/ami/Assignment1_Calculator.vb).
    *   Insert your **two screenshots** from the calculator tests.
4. Create a heading: `ASSIGNMENT 2: ARRAY CLASS DEMONSTRATION`.
    *   Paste the source code from [Assignment2_ArrayDemo.vb](file:///Users/mac/ami/Assignment2_ArrayDemo.vb).
    *   Insert your **screenshot** of the black console window.
5. Go to `File > Save As`.
6. Select **PDF** as the file type.
7. Save it and **double-check** it looks clean.
8. Upload this **single PDF** to your LMS before **January 6th, 2026**.

---
**Done! You are now ready to submit.**
