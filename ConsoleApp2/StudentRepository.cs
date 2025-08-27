namespace ConsoleApp2;
using System.Text.Json;


public class StudentRepository: IRepository<Student>
{
    private static StudentRepository instance;
    private  List<Student> students=new List<Student>();
    private static Dictionary<int, Student> studentDict = new Dictionary<int, Student>();

     public int assignID()
     {
         int newId = studentDict.Any() ? studentDict.Keys.Max() + 1 : 1;
         return newId;
         
     } 
  

    private StudentRepository() // Singleton: private constructor
    {
        students = new List<Student>();
        studentDict = new Dictionary<int, Student>();
    } 
    public static StudentRepository GetInstance()
    {
        if (instance == null)
        {
            instance = new StudentRepository();
        }
        return instance;
    }

    public void AddMember(Student student)
    {
        students.Add(student);
        studentDict.Add(student.id, student);
    }

    public void GetAll()
    {
        foreach (var student in  studentDict )
        {
            Console.WriteLine(student.Value.ToString());
        }
       
    }
    public void ArrangeAndPrintByGPA()
    {
        var orderedStudents = students
            .OrderByDescending(s => s.gpa)  
            .ToList();

        Console.WriteLine("Students arranged by GPA :");
        foreach (var student in orderedStudents)
        {
            Console.WriteLine($"ID: {student.id}, Name: {student.name}, GPA: {student.gpa:F2}");
        }
    }


    public  void GetById(int id)
    {
        if (studentDict.TryGetValue(id, out Student student))
        {
            Console.WriteLine(student.ToString());
        }
        else
        {
            throw new KeyNotFoundException($"Student with ID {id} not found.");
        }
        
    }
    public static  Student GetStudentById(int id)
    {
        if (studentDict.TryGetValue(id, out Student student))
        {
           return student;
        }
        else
        {
            throw new KeyNotFoundException($"Student with ID {id} not found.");
        }
        
    }

    public void Search(string criteria)
    {
        throw new NotImplementedException();
    }

    public  static bool  Search(int id)
    {
        if (studentDict.TryGetValue(id, out Student student))
        {
            return true;
        }
        else
        {
            return false;
            //throw new KeyNotFoundException($"Student with ID {id} not found.");
        }
    }
    // public static bool find(string term)
    // {
    //     // if (string.IsNullOrWhiteSpace(term)) return students.AsEnumerable();
    //     // return students.Where(s => s.name.ToLower().Contains(term.ToLower()) || s.name.ToLower().Contains(term.ToLower()));
    // }
     

    public IEnumerable<Student> GetSortedByGPA()
    {
        return students.OrderByDescending(s => s.gpa);
    }


    public void SaveToFile(string filePath)
    {
        try
        {
            string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
        catch (Exception ex)
        {
            throw new IOException($"Error saving students to {filePath}: {ex.Message}");
        }
    }

    public void LoadFromFile(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File {filePath} does not exist. Starting with an empty exam repository.");
                return;
            }

            var json = File.ReadAllText(filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                //Console.WriteLine($"File {filePath} is empty. Starting with an empty exam repository.");
                return;
            }

            var loadedstudents = JsonSerializer.Deserialize<List<Student>>(json);
            if (loadedstudents == null || !loadedstudents.Any())
            {
                //Console.WriteLine($"No exams found in {filePath}. Starting with an empty exam repository.");
                return;
            }

            // Validate for duplicate IDs
            var seenIds = new HashSet<int>();
            foreach (var student in loadedstudents)
            {
                if (!seenIds.Add(student.id))
                {
                    Console.WriteLine($"Warning: Duplicate exam ID {student.id} found in {filePath}. Skipping this exam.");
                }
            }

            // Only clear and populate if data is valid
            students.Clear();
            studentDict.Clear();
            foreach (var student in loadedstudents)
            {
                if (seenIds.Contains(student.id)) // Only add non-duplicate exams
                {
                    students.Add(student);
                    studentDict[student.id] = student;
                }
            }

           
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Error deserializing exams from {filePath}: {ex.Message}");
            // Optionally log full exception: Console.WriteLine(ex.ToString());
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error accessing file {filePath}: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error loading exams from {filePath}: {ex.Message}");
        }
    }
}