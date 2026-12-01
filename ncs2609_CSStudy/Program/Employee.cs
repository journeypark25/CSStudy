using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

class Employee
{
    int id;
    string[] tags = new string[10];
    // 생성자
    // public Employee(int id)
    // {
    //     this.id = id;
    // }
    public Employee(int id) => this.id = id;

    ~Employee() => Debug.Write("destroy..");
    //property
    public int Id
    {
        // get
        // {
        //     return this.id;
        // }
        // set
        // {
        //     if(value>0)
        //     this.id = value;
        //     else this.id =0;

        //     this.id = (value>0)? value:0;
        // }
    get => this.id;
    set=> this.id = value>0?value:0;
    
    }
    //Indexer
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
        set=> tags[index] = value;
    }

    //event
    EventHandler notified;
    public event EventHandler notified
    {
        add
        {
            notified += value;
        }
        remove
        {
            notified-=value;
        }
        add => notified +=ValidationException;
    }
}