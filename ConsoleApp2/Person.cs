namespace ConsoleApp2;


public class Person
{
    private int ID;
    private  string Name;
    private  string Email;

    public Person(int id, string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.");
        if (!IsValidEmail(email)) throw new ArgumentException("Invalid email format.");
        this.ID = id;
        this.Name = name;
        this.Email = email;
    }
    public string name
    {
        get =>Name; 
        set => Name = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Name cannot be empty.");
    }
    
    public string email { 
        get => Email; 
        set => Email = IsValidEmail(value) ? value : throw new ArgumentException("Invalid email format.");
        
    }


    private static bool IsValidEmail(string email)
    {
        return !string.IsNullOrWhiteSpace(email) && email.Contains("@") && email.Contains(".");
    }

    public int id
    {
        get => ID;
        set => ID = value >= 0 ? value : throw new ArgumentException("ID cannot be negative.");
    }
    
    public override string ToString()
    {
        return $"ID: {id}, Name: {name}, Email: {email}";
    }
    
}