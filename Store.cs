using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Reflection;

// Windows SQLite. Bound strings use UTF-16 and SQLite copies each value.
sealed class Store : IDisposable
{
    const string Lib = "winsqlite3.dll";
    [DllImport(Lib, CharSet=CharSet.Unicode, ExactSpelling=true)] static extern int sqlite3_open16(string path, out IntPtr db);
    [DllImport(Lib)] static extern int sqlite3_close(IntPtr db);
    [DllImport(Lib, CharSet=CharSet.Unicode, ExactSpelling=true)] static extern int sqlite3_prepare16_v2(IntPtr db,string sql,int size,out IntPtr stmt,IntPtr tail);
    [DllImport(Lib, CharSet=CharSet.Unicode, ExactSpelling=true)] static extern int sqlite3_bind_text16(IntPtr stmt,int i,string value,int size,IntPtr copy);
    [DllImport(Lib)] static extern int sqlite3_bind_blob(IntPtr stmt,int i,byte[] value,int size,IntPtr copy);
    [DllImport(Lib)] static extern int sqlite3_step(IntPtr stmt);
    [DllImport(Lib)] static extern int sqlite3_finalize(IntPtr stmt);
    [DllImport(Lib)] static extern IntPtr sqlite3_column_text16(IntPtr stmt,int i);
    [DllImport(Lib)] static extern IntPtr sqlite3_column_blob(IntPtr stmt,int i);
    [DllImport(Lib)] static extern int sqlite3_column_bytes(IntPtr stmt,int i);
    IntPtr db;

    public Store(string path)
    {
        try
        {
            Check(sqlite3_open16(path,out db));
            using var reader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("schema.sql"));
            foreach(string sql in reader.ReadToEnd().Split(';',StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                Run(sql,null);
            Run("PRAGMA foreign_keys=ON",null);
        }
        catch { Dispose(); throw; }
    }

    public void Dispose()
    {
        if(db!=IntPtr.Zero) sqlite3_close(db);
        db=IntPtr.Zero;
    }

    static void Check(int result)
    {
        if(result!=0) throw new IOException("Database operation failed.");
    }

    void Run(string sql, Action<IntPtr> row, params object[] args)
    {
        Check(sqlite3_prepare16_v2(db,sql,-1,out var stmt,IntPtr.Zero));
        try
        {
            var copy = new IntPtr(-1);
            for(int i=0;i<args.Length;i++)
                Check(args[i] is byte[] bytes
                    ? sqlite3_bind_blob(stmt,i+1,bytes,bytes.Length,copy)
                    : sqlite3_bind_text16(stmt,i+1,(string)args[i],-1,copy));
            int result;
            while((result=sqlite3_step(stmt))==100) row?.Invoke(stmt);
            if(result!=101) Check(result);
        }
        finally { sqlite3_finalize(stmt); }
    }

    static byte[] Blob(IntPtr stmt,int index,int length)
    {
        if(sqlite3_column_bytes(stmt,index)!=length) throw new IOException();
        var bytes=new byte[length];
        Marshal.Copy(sqlite3_column_blob(stmt,index),bytes,0,length);
        return bytes;
    }

    static byte[] Hash(string password,byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password,salt,600_000,HashAlgorithmName.SHA256,32);

    public void Register(string user,string password)
    {
        var salt=RandomNumberGenerator.GetBytes(16);
        Run("INSERT INTO Users(Username,Salt,Hash) VALUES(?,?,?)",null,user,salt,Hash(password,salt));
    }

    public bool Verify(string user,string password)
    {
        byte[] salt=new byte[16], expected=new byte[32];
        bool found=false;
        Run("SELECT Salt,Hash FROM Users WHERE Username=?",s=>{
            salt=Blob(s,0,16);
            expected=Blob(s,1,32);
            found=true;
        },user);
        return CryptographicOperations.FixedTimeEquals(Hash(password,salt),expected) && found;
    }

    public void Add(string user,string name,string course) =>
        Run("INSERT INTO Students(Owner,Name,Course) VALUES(?,?,?)",null,user,name,course);

    public List<string[]> Rows(string user)
    {
        var rows=new List<string[]>();
        Run("SELECT Name,Course FROM Students WHERE Owner=? ORDER BY Name,Course",s=>
            rows.Add(new[]{Marshal.PtrToStringUni(sqlite3_column_text16(s,0)),
                           Marshal.PtrToStringUni(sqlite3_column_text16(s,1))}),user);
        return rows;
    }
}
