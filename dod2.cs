using System;
using System.Windows.Forms;

public class MyForm : Form
{
    private Button myButton;
    private TextBox myTextBox;

    public MyForm()
    {
        this.Text = "Іванова 2 додаткове";
        this.Size = new System.Drawing.Size(300, 200);
        myButton = new Button();
        myButton.Text = "Чарівна кнопка";
        myButton.Location = new System.Drawing.Point(100, 50);
	myButton.Size = new System.Drawing.Size(150, 30);
        myButton.Click += new EventHandler(Button_Click);
        myTextBox = new TextBox();
        myTextBox.Location = new System.Drawing.Point(50, 100);
        myTextBox.Size = new System.Drawing.Size(150, 20);
        myTextBox.Text = "Ця кнопка виконує int21";
        this.Controls.Add(myButton);
        this.Controls.Add(myTextBox);
    }
    private void Button_Click(object sender, EventArgs e)
    {
        myTextBox.Text = "На жаль це не асемблер";
        MessageBox.Show("Або на щастя");
    }

    public static int Main()
    {
        Application.Run(new MyForm());
        return 0;
    }
}