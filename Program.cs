using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

static class Program
{
    internal static string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ButialRoster");

    [STAThread]
    static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        if(args.Length==1 && args[0]=="--check") { Checks.Run(); return; }
        Try("startup","",()=>{
            Directory.CreateDirectory(Folder);
            using var db=new Store(Path.Combine(Folder,"roster.db"));
            using var login=new LoginForm(db);
            if(login.ShowDialog()==DialogResult.OK)
                Application.Run(new MainForm(login.Username,db));
        });
    }

    internal static void Log(string level,string message)
    {
        try
        {
            File.AppendAllText(Path.Combine(Folder,"events.log"),
                $"{DateTimeOffset.Now:O} {level} {Application.ProductVersion} {message.ReplaceLineEndings(" ")}\r\n");
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException)
        { MessageBox.Show("Cannot write the event log. Check AppData permissions and space."); }
    }

    internal static void Try(string action,string user,Action work)
    {
        try { work(); }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException)
        {
            Log("ERROR",$"{action} failed for {user} ({e.GetType().Name})");
            MessageBox.Show($"Could not complete {action}. Check for duplicate entries, locked files or folder permissions.");
        }
    }

    internal static void Export(Store db,string user,string path)
    {
        static string Quote(string text)
        {
            if("=+-@".Contains(text.TrimStart()[0])) text="'"+text;
            return "\"" + text.Replace("\"","\"\"") + "\"";
        }
        var rows=db.Rows(user);
        using var file=new StreamWriter(path,false,new UTF8Encoding(true));
        file.WriteLine("Name,Course");
        foreach(var row in rows) file.WriteLine(Quote(row[0])+","+Quote(row[1]));
    }
}

class LoginForm : Form
{
    readonly TextBox user=new(){PlaceholderText="Username",MaxLength=48};
    readonly TextBox password=new(){PlaceholderText="Password",UseSystemPasswordChar=true,MaxLength=256};
    public string Username => user.Text.Trim();

    public LoginForm(Store db)
    {
        Text="Course roster";
        StartPosition=FormStartPosition.CenterScreen;
        ClientSize=new Size(380,260);
        FormBorderStyle=FormBorderStyle.FixedDialog;
        MaximizeBox=false;
        var title=new Label{Text="Sign in to your roster",Font=new Font("Segoe UI",15,FontStyle.Bold)};
        var login=new Button{Text="Sign in"};
        var create=new Button{Text="Create account"};
        Controls.AddRange([title,user,password,login,create]);
        title.SetBounds(28,24,324,45);
        user.SetBounds(28,82,324,30);
        password.SetBounds(28,125,324,30);
        login.SetBounds(28,183,146,40);
        create.SetBounds(184,183,168,40);
        AcceptButton=login;
        create.Click+=(_,_)=>Program.Try("account save",Username,()=>{
            if(Username.Length==0 || password.Text.Trim().Length<12)
            { MessageBox.Show("Enter a username and at least 12 password characters."); return; }
            db.Register(Username,password.Text);
            password.Clear();
            MessageBox.Show("Account created. Enter your password to sign in.");
        });
        login.Click+=(_,_)=>Program.Try("login",Username,()=>{
            bool ok=db.Verify(Username,password.Text);
            password.Clear();
            if(ok) DialogResult=DialogResult.OK;
            else
            {
                Program.Log("WARN","Failed login for "+Username);
                MessageBox.Show("Invalid username or password");
            }
        });
    }
}

class MainForm : Form
{
    public MainForm(string user,Store db)
    {
        Text=$"Course roster   |   {user}   |   v{Application.ProductVersion}";
        StartPosition=FormStartPosition.CenterScreen;
        ClientSize=new Size(720,460);
        MinimumSize=Size;
        var name=new TextBox{PlaceholderText="Student name",MaxLength=120};
        var course=new TextBox{PlaceholderText="Course",MaxLength=80};
        var add=new Button{Text="Add student"};
        var export=new Button{Text="Export CSV"};
        var table=new ListView{View=View.Details,FullRowSelect=true,GridLines=true,
            Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right};
        table.Columns.Add("Student",370);
        table.Columns.Add("Course",275);
        Controls.AddRange([name,course,add,export,table]);
        name.SetBounds(20,24,230,30);
        course.SetBounds(260,24,180,30);
        add.SetBounds(450,20,120,34);
        export.SetBounds(580,20,120,34);
        table.SetBounds(20,75,680,365);
        var setting=Path.Combine(Program.Folder,"course-"+Convert.ToHexString(Encoding.UTF8.GetBytes(user))+".txt");
        Program.Try("course load",user,()=>{ if(File.Exists(setting)) course.Text=File.ReadAllText(setting); });
        void Reload()
        {
            table.Items.Clear();
            foreach(var row in db.Rows(user)) table.Items.Add(new ListViewItem(row));
        }
        Reload();
        add.Click+=(_,_)=>Program.Try("student save",user,()=>{
            if(name.Text.Trim()=="" || course.Text.Trim()=="")
            { MessageBox.Show("Enter both a name and a course."); return; }
            db.Add(user,name.Text.Trim(),course.Text.Trim());
            name.Clear();
            Reload();
            Program.Try("last course save",user,()=>File.WriteAllText(setting,course.Text.Trim()));
        });
        export.Click+=(_,_)=>Program.Try("report save",user,()=>{
            using var dialog=new SaveFileDialog{Filter="CSV files|*.csv",FileName="Roster.csv"};
            if(dialog.ShowDialog()==DialogResult.OK)
            {
                if(!dialog.FileName.EndsWith(".csv",StringComparison.OrdinalIgnoreCase))
                { MessageBox.Show("Choose a .csv file."); return; }
                Program.Export(db,user,dialog.FileName);
                MessageBox.Show("Report saved.");
            }
        });
    }
}
