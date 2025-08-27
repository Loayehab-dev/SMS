using System.Text.Json;

namespace ConsoleApp2;

public class ExamRepository:IRepository<Exam>
{
    private static ExamRepository instance;
    private  List<Exam> exams=new List<Exam>();
    private static Dictionary<int, Exam> examDict = new Dictionary<int, Exam>();

    

    private ExamRepository() // Singleton: private constructor
    {
        exams= new List<Exam>();
        examDict = new Dictionary<int,Exam>();
    } 
    public static ExamRepository GetInstance()
    {
        if (instance == null)
        {
            instance = new  ExamRepository();
        }
        return instance;
    }
    public int assignID()
    {
        int newId = examDict.Any() ? examDict.Keys.Max() + 1 : 1;
        return newId;
    }

    public static Exam SubjectName(int id)
    {
        if (examDict.TryGetValue(id, out Exam ex))
        {
            return ex;
        }
        else
        {
            throw new KeyNotFoundException($"Exam with ID {id} not found.");
        }
    }

    public void AddMember(Exam member)
    {
        exams.Add(member);
        examDict.Add(member.id, member);
    }

   

    public void GetAll()
    {
        foreach (var result in  examDict )
        {
            Console.WriteLine(result.Value.ToString());
        }
    }
    
    public void GetById(int id)
    {
        if (examDict.TryGetValue(id, out Exam exam))
        {
            Console.WriteLine(exam.ToString());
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

     public void SaveToFile(string filePath)
    {
        try
        {
            string json = JsonSerializer.Serialize(exams, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath,json);
        }
        catch (Exception ex)
        {
            throw new IOException($"Error saving exam to {filePath}: {ex.Message}");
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
                Console.WriteLine($"File {filePath} is empty. Starting with an empty exam repository.");
                return;
            }

            var loadedExam = JsonSerializer.Deserialize<List<Exam>>(json);
            if (loadedExam == null || !loadedExam.Any())
            {
                Console.WriteLine($"No exams found in {filePath}. Starting with an empty exam repository.");
                return;
            }

            // Validate for duplicate IDs
            var seenIds = new HashSet<int>();
            foreach (var exam in loadedExam)
            {
                if (!seenIds.Add(exam.id))
                {
                    Console.WriteLine($"Warning: Duplicate exam ID {exam.id} found in {filePath}. Skipping this exam.");
                }
            }

            // Only clear and populate if data is valid
            exams.Clear();
            examDict.Clear();
            foreach (var exam in loadedExam)
            {
                if (seenIds.Contains(exam.id)) // Only add non-duplicate exams
                {
                    exams.Add(exam);
                    examDict[exam.id] = exam;
                }
            }

            Console.WriteLine($"Successfully loaded {exams.Count} exams from {filePath}.");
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