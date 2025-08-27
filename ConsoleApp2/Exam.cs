namespace ConsoleApp2;

using System.Text.Json.Serialization;

public class Exam
{

    private int Id;
    private SubjectExam Subject;
    private DateTime _date;
   
    public Exam() {}

   
    public Exam(int _Id,string subject, DateTime date)
    {
        if (string.IsNullOrWhiteSpace(subject)) throw new ArgumentException("Subject cannot be empty.");
        if (Enum.TryParse(subject, true, out SubjectExam parsSubject))
        {
            this.Subject = parsSubject;
        }
        else
        {
            throw new ArgumentException("  please Ensure that the  subject is within  the list :\n          Math,\n        Biology,\n        Arabic,\n        English,\n        History");
            
        } 
        this._date =date ;
        this.Id = _Id;
    }
    

    public string subject
    {
        get { return 
            this.Subject.ToString();
            
        }
        set
        {
            if (Enum.TryParse(value, true, out SubjectExam parsedSubject))
            {
                this.Subject = parsedSubject;
            }
            else
            {
                throw new ArgumentException("please Ensure that the  subject is within  the list :\n Math,\n        Biology,\n        Arabic,\n        English,\n        History");
            }
        }
    }
    public string Date
    {
        get => _date.ToString("yyyy-MM-dd"); // always return in yyyy-MM-dd format
        set
        {
            if (!DateTime.TryParseExact(value, "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out var parsedDate))
            {
                throw new ArgumentException("Date must be in format yyyy-MM-dd.");
            }

            _date = parsedDate;
        }
    }

    public int id
    {
        get => Id;
        set => Id = value >= 0 ? value : throw new ArgumentException("ID cannot be negative.");
    }

    public override string ToString()
   
    {
        return $"Exam: ID={id}, Subject={Subject}, Date={Date:yyyy-MM-dd}";
    }

    public enum SubjectExam
    {
        Math,
        Biology,
        Arabic,
        English,
        History
    }

}