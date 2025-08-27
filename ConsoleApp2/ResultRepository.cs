namespace ConsoleApp2;

using System.Text.Json;


public class ResultRepository:IRepository<Result>
{
    private static ResultRepository instance;
    private  List<Result> results=new List<Result>();
    private Dictionary<int, Result> resultDict = new Dictionary<int, Result>();
   
   
    
    public int assignID()
    {
        int newId = resultDict.Any() ? resultDict.Keys.Max() + 1 : 1;
        return newId;
         
    }
    
    private ResultRepository() // Singleton: private constructor
    {
        results = new List<Result>();
        resultDict = new Dictionary<int,Result>();
    } 
    public static ResultRepository GetInstance()
    {
        if (instance == null)
        {
            instance = new ResultRepository();
        }
        return instance;
    }
    
    public void CalculateAndSaveGPAForStudents()
    {
        var studentRepo = StudentRepository.GetInstance();

        var gpaData = results
            .GroupBy(r => r.studentId)
            .Select(g => new
            {
                StudentId = g.Key,
                GPA = g.Average(r => r.score) / 25.0 
            })
            .ToList();

        foreach (var gpaRecord in gpaData)
        {
            var student = StudentRepository.GetStudentById(gpaRecord.StudentId);
            if (student != null)
            {
                student.gpa = gpaRecord.GPA; 
            }
        }
    }
   
    public void AddMember(Result member)
    {
        results.Add(member);
        resultDict.Add(member.id, member);
    }

    public void GetAll()
    {
        foreach (var result in  resultDict )
        {
            Console.WriteLine(result.Value.ToString());
        }
    }

    public void GetById(int id)
    {
        if (resultDict.TryGetValue(id, out Result res))
        {
            Console.WriteLine(res.ToString());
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

    public void ArrangeResults()
    {
        var top3PerSubject = results
            .GroupBy(e => e.examId)                           // group by subject
            .Select(g => new
            {
                Subject = g.Key,
                Top3 = g.OrderByDescending(e => e.score)       // order by score
                    .Take(3)                              // first 3
                    .ToList()
            })
            .ToList();
        
        foreach (var subjectGroup in top3PerSubject)
        {
           var sub= ExamRepository.SubjectName(subjectGroup.Subject);
           Console.WriteLine($"Subject :{sub.subject}");
           
            foreach (var res in subjectGroup.Top3)
            {
                var NAME=StudentRepository.GetStudentById(res.studentId);
                Console.WriteLine($"Student ID:{res.studentId} - name  : {NAME.name} - Score: {res.score}");
            }
        }
    }

    public void DisplayScores()
    {
        var gradesBySubject = results
            .GroupBy(e => e.examId) // group by subject
            .ToList();

        foreach (var subjectGroup in gradesBySubject)
        {
          var subname=  ExamRepository.SubjectName(subjectGroup.Key);
            Console.WriteLine($"Subject: {subname.subject}");
           
            foreach (var exam in subjectGroup.OrderByDescending(e => e.score)) // sort by score if you like
            {
              var NAME=StudentRepository.GetStudentById(exam.studentId);
                Console.WriteLine($"Student ID:{exam.studentId} - Name  : {NAME.name} - Score: {exam.score}");
            }
            Console.WriteLine();
        }

    }

     public void SaveToFile(string filePath)
    {
        try
        {
            string json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });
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
                var loadedres = JsonSerializer.Deserialize<List<Result>>(json);

                results.Clear();
                resultDict.Clear();

                if (loadedres != null)
                {
                    foreach (var res in loadedres)
                    { 
                        results.Add(res);
                        resultDict[res.id] = res;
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