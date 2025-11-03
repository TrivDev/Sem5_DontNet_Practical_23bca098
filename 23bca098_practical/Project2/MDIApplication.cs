using System;
using System.Windows.Forms;

public class ParentForm : Form
{
    public ParentForm()
    {
        IsMdiContainer = true;
        Text = "MDI Parent Form";
        Size = new System.Drawing.Size(800, 600);
        
        MenuStrip m = new MenuStrip();
        ToolStripMenuItem s = new ToolStripMenuItem("Student");
        ToolStripMenuItem a = new ToolStripMenuItem("Add");
        ToolStripMenuItem v = new ToolStripMenuItem("View");
        ToolStripMenuItem arrayMenu = new ToolStripMenuItem("Array Handler");
        
        a.Click += (x,y) => { 
            var addForm = new AddStudentForm();
            addForm.MdiParent = this;
            addForm.Show(); 
        };
        v.Click += (x,y) => { 
            var viewForm = new ViewStudentForm();
            viewForm.MdiParent = this;
            viewForm.Show(); 
        };
        arrayMenu.Click += (x,y) => {
            var arrayForm = new ArrayHandlerForm();
            arrayForm.MdiParent = this;
            arrayForm.Show();
        };
        
        s.DropDownItems.Add(a);
        s.DropDownItems.Add(v);
        m.Items.Add(s);
        m.Items.Add(arrayMenu);
        Controls.Add(m);
    }
}

public class AddStudentForm : Form
{
    TextBox t1, t2, t3;
    Button b;
    Label l1, l2, l3;
    
    public AddStudentForm()
    {
        Text = "Add Student";
        Size = new System.Drawing.Size(300, 200);
        
        l1 = new Label() { Text = "Roll No:", Location = new System.Drawing.Point(10, 20) };
        t1 = new TextBox() { Location = new System.Drawing.Point(80, 20) };
        
        l2 = new Label() { Text = "Name:", Location = new System.Drawing.Point(10, 50) };
        t2 = new TextBox() { Location = new System.Drawing.Point(80, 50) };
        
        l3 = new Label() { Text = "Marks:", Location = new System.Drawing.Point(10, 80) };
        t3 = new TextBox() { Location = new System.Drawing.Point(80, 80) };
        
        b = new Button() { Text = "Add", Location = new System.Drawing.Point(80, 110) };
        b.Click += (s,e) => MessageBox.Show("Student Added Successfully!");
        
        Controls.Add(l1);
        Controls.Add(t1);
        Controls.Add(l2);
        Controls.Add(t2);
        Controls.Add(l3);
        Controls.Add(t3);
        Controls.Add(b);
    }
}

public class ViewStudentForm : Form
{
    ListBox l;
    
    public ViewStudentForm()
    {
        Text = "View Students";
        Size = new System.Drawing.Size(300, 200);
        
        l = new ListBox() { Dock = DockStyle.Fill };
        l.Items.Add("Roll No: 101, Name: Madhav Trivedi, Marks: 85.5");
        l.Items.Add("Roll No: 102, Name: Dhaval Lalvani, Marks: 92.3");
        Controls.Add(l);
    }
}

public class ArrayHandlerForm : Form
{
    TextBox indexInput;
    Button testButton;
    Label resultLabel;
    
    public ArrayHandlerForm()
    {
        Text = "Array Handler";
        Size = new System.Drawing.Size(300, 150);
        
        Label instruction = new Label() { 
            Text = "Enter index (0-4):", 
            Location = new System.Drawing.Point(10, 20) 
        };
        
        indexInput = new TextBox() { Location = new System.Drawing.Point(120, 20) };
        testButton = new Button() { 
            Text = "Test Array Access", 
            Location = new System.Drawing.Point(10, 50) 
        };
        
        resultLabel = new Label() { 
            Location = new System.Drawing.Point(10, 80),
            Size = new System.Drawing.Size(250, 20)
        };
        
        testButton.Click += TestArrayAccess;
        
        Controls.Add(instruction);
        Controls.Add(indexInput);
        Controls.Add(testButton);
        Controls.Add(resultLabel);
    }
    
    private void TestArrayAccess(object sender, EventArgs e)
    {
        int[] numbers = { 10, 20, 30, 40, 50 };
        
        try
        {
            int index = int.Parse(indexInput.Text);
            resultLabel.Text = "Element at index " + index + ": " + numbers[index];
            resultLabel.ForeColor = System.Drawing.Color.Green;
        }
        catch (IndexOutOfRangeException)
        {
            resultLabel.Text = "Error: Index is out of range!";
            resultLabel.ForeColor = System.Drawing.Color.Red;
        }
        catch (FormatException)
        {
            resultLabel.Text = "Error: Please enter a valid integer!";
            resultLabel.ForeColor = System.Drawing.Color.Red;
        }
    }
}

public class Program
{
    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new ParentForm());
    }
}