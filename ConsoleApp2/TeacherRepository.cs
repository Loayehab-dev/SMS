namespace ConsoleApp2;
using System.Text.Json;



public class TeacherRepository:IRepository<Teacher>
{
       private static TeacherRepository instance;
       private  List<Teacher> teachers=new List<Teacher>();
       private Dictionary<int, Teacher> teachertDict = new Dictionary<int, Teacher>();

     public int assignID()
     {
         int newId = teachertDict.Any() ? teachertDict.Keys.Max() + 1 : 1;
         return newId;
         
     } 
    
    private TeacherRepository() // Singleton: private constructor
    {
        teachers = new List<Teacher>();
        teachertDict = new Dictionary<int, Teacher>();
    } 
    public static TeacherRepository GetInstance()
    {
        if (instance == null)
        {
            instance = new TeacherRepository();
        }
        return instance;
    }

    public void AddMember(Teacher teacher)
    {
        teachers.Add(teacher);
        teachertDict.Add(teacher.id, teacher);
    }

    public void GetAll()
    {
        foreach (var teacher in teachers)
        {
            Console.WriteLine(teacher.ToString());
        }
    }

    public void GetById(int id)
    {
        if (teachertDict.TryGetValue(id, out Teacher teacher))
        {
            Console.WriteLine( teacher.ToString());
        }
        else
        {
            throw new KeyNotFoundException($"Student with ID {id} not found.");
        }
    }
    
    public void SaveToFile(string filePath)
    {
        try
        {
            string json = JsonSerializer.Serialize(teachers, new JsonSerializerOptions { WriteIndented = true });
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
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                var loadedStudents = JsonSerializer.Deserialize<List<Teacher>>(json);

                teachers.Clear();
                teachertDict.Clear();

                if (loadedStudents != null)
                {
                    foreach (var teacher in loadedStudents)
                    { 
                        teachers.Add(teacher);
                        teachertDict[teacher.id] = teacher;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading students: {ex.Message}");
        }
    }

}