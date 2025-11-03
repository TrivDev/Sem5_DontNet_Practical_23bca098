using System;
using System.Windows.Forms;

public class ParentForm : Form
{
    public ParentForm()
    {
        IsMdiContainer = true;
        MenuStrip m = new MenuStrip();
        ToolStripMenuItem s = new ToolStripMenuItem("Student");
        ToolStripMenuItem a = new ToolStripMenuItem("Add");
        ToolStripMenuItem v = new ToolStripMenuItem("View");
        a.Click += (x,y) => { new AddStudentForm().Show(); };
        v.Click += (x,y) => { new ViewStudentForm().Show(); };
        s.DropDownItems.Add(a);
        s.DropDownItems.Add(v);
        m.Items.Add(s);
        Controls.Add(m);
    }
}

public class AddStudentForm : Form
{
    TextBox t1, t2, t3;
    Button b;
    
    public AddStudentForm()
    {
        t1 = new TextBox();
        t2 = new TextBox();
        t3 = new TextBox();
        b = new Button();
        b.Text = "Add";
        b.Click += (s,e) => MessageBox.Show("Added");
        Controls.Add(t1);
        Controls.Add(t2);
        Controls.Add(t3);
        Controls.Add(b);
    }
}

public class ViewStudentForm : Form
{
    ListBox l;
    
    public ViewStudentForm()
    {
        l = new ListBox();
        l.Items.Add("Student 1");
        l.Items.Add("Student 2");
        Controls.Add(l);
    }
}

public class Program
{
    [STAThread]
    public static void Main()
    {
        Application.Run(new ParentForm());
    }
}