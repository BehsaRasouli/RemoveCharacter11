RemoveCharacter
✂️ Simple Character Remover – C# WinForms Application

RemoveCharacter is a lightweight Windows Forms application that allows you to remove any character from a string based on its position.
It’s a clean and simple tool, great for beginners learning about string manipulation, event handling, and WinForms UI development in C#.

🚀 Features

🔤 Input any text

🔢 Enter the character index you want to remove (1-based index)

✂️ Removes the character using C#’s built-in Remove() method

🖥️ Minimal, user-friendly interface

⚠️ Basic validation to prevent invalid index input

📌 How It Works

Type your text in TextBox1

Enter the character position you want to remove in TextBox2

Click the Remove button

The result will be displayed in the Label

🧠 Core Code
string a = textBox1.Text;
int i = int.Parse(textBox2.Text) - 1;

if (i >= 0 && i < a.Length)
{
    a = a.Remove(i, 1);
    label1.Text = a;
}

📷 Screenshot (Optional)
📌 

![RemoveCharacter](https://github.com/user-attachments/assets/68dac075-1008-4ba5-b347-8a41f8826295)



🛠 Technologies Used

C#

.NET Framework / .NET (depending on your project version)

Windows Forms (WinForms)



⭐ If you like this project...

Don’t forget to star ⭐ the repository — it really helps!
