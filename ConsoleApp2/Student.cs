namespace ConsoleApp2;

public class Student:Person
{
    
    private int Level;
    private double GPA;
    
   
    
    public Student(int id, string name, string email, int level) :
        base(id, name, email )
    {
        if (level <= 0 || level>4) 
            throw new ArgumentException("Level must be between 1 And 4.");
        this.Level = level;
        this.GPA = 0.0;
    }

    public int level
    {
        get => Level;
        set => Level = (value > 0 && level<=4 )? value : throw new ArgumentException("Level must be positive.");
    }

    public double gpa
    {
        get => GPA;
        set => GPA = value >= 0 ? value : throw new ArgumentException("GPA cannot be negative.");
    }

    public override string ToString()
    {
        return $"{base.ToString()} Level: {level}, GPA: {GPA}";
    }
    
   

    
}