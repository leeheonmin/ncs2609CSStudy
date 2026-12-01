using System.Diagnostics;
using System.Windows.Documents.DocumentStructures;

class Employee
{
    int id;
    string[] tags = new string[10];

    // public Employee(int id)
    // {
    //     this.id = id;
    // }

    public Employee(int id) => this.id = id;

    // ~Employee()
    // {
    //     Debug.Write("destroy...");
    // }
    ~Employee() => Debug.Write("destroy");

    public int Id
    {
        // get
        // {
        //     return this.id;
        // }
        // set
        // {
        //     this.id = (value > 0) ? value : 0;
        // }
        get => this.id;
        set => this.id = (value > 0) ? value : 0;
    }

    public string this[int index]
    {
        // get
        // {
        //     return tags[index];
        // }
        // set
        // {
        //     tags[index] = value;
        // }
        get => tags[index];
        set => tags[index] = value;
    }

    private EventHandler notified;
    public event EventHandler Notified
    {
    //     add
    //     {
    //         this.notified += value;
    //     }
    //     remove
    //     {
    //         this.notified -= value;
    //     }
        add => this.notified += value;
        remove => this.notified -= value;
    }
}