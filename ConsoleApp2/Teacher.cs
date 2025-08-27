namespace ConsoleApp2;


public class Teacher : Person
{
    private SubjectEnum Subject; 

    public Teacher(int id, string name, string email, string subject) :
        base(id, name, email)
    {
        if (Enum.TryParse(subject, true, out SubjectEnum parsedSubject))
        {
            this.Subject = parsedSubject;
        }
        else
        {
            throw new ArgumentException("  please Ensure that the  subject is within  the list :\n          Math,\n        Biology,\n        Arabic,\n        English,\n        History");
            
        }
    }

    public enum SubjectEnum
    {
        Math,
        Biology,
        Arabic,
        English,
        History
    }

    public string subject
    {
        get { return 
            this.Subject.ToString();
            
        }
        set
        {
            if (Enum.TryParse(value, true, out SubjectEnum parsedSubject))
            {
                this.Subject = parsedSubject;
            }
            else
            {
                throw new ArgumentException("please Ensure that the  subject is within  the list :\n Math,\n        Biology,\n        Arabic,\n        English,\n        History");
            }
        }
    }

    public override string ToString()
    {
        return $" {base.ToString()} Subject: {subject}"  ;
    }
}