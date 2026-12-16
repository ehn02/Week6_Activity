using System;
using System.IO;
using System.Windows.Forms;

static class Checks
{
    public static void Run()
    {
        var folder=Directory.CreateTempSubdirectory("RosterCheck");
        Program.Folder=folder.FullName;
        var id=Guid.NewGuid().ToString();
        var secret=Guid.NewGuid().ToString();
        var path=Path.Combine(folder.FullName,"check.db");
        try
        {
            using(var db=new Store(path))
            {
                db.Register(id,secret);
                db.Register(id+"2",secret);
                if(!db.Verify(id,secret)||db.Verify(id,secret+"x")||db.Verify(id+"?",secret))
                    throw new Exception("Authentication");
                db.Add(id,"Reyes, \"Jo\"","ITELEC2");
                if(db.Rows(id+"2").Count!=0) throw new Exception("Isolation");
            }
            using var reopened=new Store(path);
            var csv=Path.Combine(folder.FullName,"test.csv");
            Program.Export(reopened,id,csv);
            if(File.ReadAllLines(csv)[1]!="\"Reyes, \"\"Jo\"\"\",\"ITELEC2\"") throw new Exception("CSV");
            Program.Log("WARN","Failed login for "+id);
            Console.WriteLine(File.ReadAllText(Path.Combine(folder.FullName,"events.log")));
            using var login=new LoginForm(reopened);
            login.Shown+=(_,_)=>login.Close();
            if(login.ShowDialog()==DialogResult.OK) throw new Exception("Cancel");
            using var accepted=new LoginForm(reopened);
            accepted.Shown+=(_,_)=>{
                ((TextBox)accepted.Controls[1]).Text=id;
                ((TextBox)accepted.Controls[2]).Text=secret;
                ((Button)accepted.AcceptButton).PerformClick();
            };
            if(accepted.ShowDialog()!=DialogResult.OK) throw new Exception("Sign in");
            using var main=new MainForm(accepted.Username,reopened);
            main.Shown+=(_,_)=>{
                main.Controls[0].Text="Rivera";
                main.Controls[1].Text="Week 6";
                ((Button)main.Controls[2]).PerformClick();
                main.Close();
            };
            main.ShowDialog();
            using var next=new MainForm(id,reopened);
            if(next.Controls[1].Text!="Week 6" || reopened.Rows(id).Count!=2)
                throw new Exception("Course persistence");
            Console.WriteLine("PASS");
        }
        finally { folder.Delete(true); }
    }
}

