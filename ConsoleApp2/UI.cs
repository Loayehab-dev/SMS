namespace ConsoleApp2;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json.Serialization;
public  struct UI
{
    private static ExamRepository examrepo;
    private static StudentRepository studentrepo;
    private static TeacherRepository teacherrepo;
    private static ResultRepository resultrepo;
    private static string efilepath = "Exams.json";
    private static string sfilepath = "Students.json";
    private static string tfilepath = "Teachers.json";
    private static string rfilepath = "Results.json";
    public static void FetchData()
    {
             examrepo    = ExamRepository.GetInstance();
            studentrepo = StudentRepository.GetInstance();
            teacherrepo = TeacherRepository.GetInstance();
            resultrepo  = ResultRepository.GetInstance();
            LoadData();
    }

    public static void Smile()
    {
        string smiley = @"
    _____
   /    /|_ ___________________________________________
  /    // /|                                          /|
 (====|/ //  Welcome To Student Management System... / |
  (=====|/      Made BY Eng.Loay          (  ' )    / .|
 (====|/                                   \__/    / /||
/_________________________________________________/ / ||
|  _____________________________________________  ||  ||
| ||                                            | ||
| ||                                            | ||
| |                                             | |  
";





        Console.WriteLine(smiley);
    }
    public static void PrintMenu()
    {


        Console.WriteLine("\n**********  Main Menu  ***********");
        Console.WriteLine("*  1. Add Student                 *");
        Console.WriteLine("*  2. Add Teacher                 *");
        Console.WriteLine("*  3. Add Exam                    *");
        Console.WriteLine("*  4. Record Exam Result          *");
        Console.WriteLine("*  5. Display/Search/Sort Students*");
        Console.WriteLine("*  6. Display Student Grades      *");
        Console.WriteLine("*  7. Top 3 Students by Subject   *");
        Console.WriteLine("*  8. Save Data to JSON           *");
        Console.WriteLine("*  9. Load Data from JSON         *");
        Console.WriteLine("*  10. Export Data to CSV         *");
        Console.WriteLine("*  11. Exit                       *");
        Console.WriteLine("***********************************");
    }
   public static void AddStudent()
    {
        
        try
        {
            Console.Write("Name: ");
            string fname = Console.ReadLine();
        
            Console.Write("Email: ");
            string email = Console.ReadLine();
       
            Console.Write(" level: ");
            if (!int.TryParse(Console.ReadLine(), out int level))
            {
                Console.WriteLine("Invalid level. Must be a number.");
                return;
            }

            int id = studentrepo.assignID();
            var student = new Student(id,fname, email, level);
            studentrepo.AddMember(student);
            Console.WriteLine($"Student added with ID: {student.id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding student: {ex.Message}");
        }
    }

   public static void AddTeacher()
    {
       
        try
        {
            Console.Write(" Enter Teacher name: ");
            string fname = Console.ReadLine();
        
            Console.Write(" email: ");
            string email = Console.ReadLine();
       
            Console.Write(" Subject : ");
            string subject = Console.ReadLine();
            int id = teacherrepo.assignID();
            var teacher = new Teacher(id,fname, email, subject);
            teacherrepo.AddMember(teacher);
            Console.WriteLine($"Teacher added with ID: {teacher.id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding teacher: {ex.Message}");
        }
        
    }

    public static void AddResult()
    {
        try
        {
            Console.WriteLine("Enter Student ID :");
            int.TryParse(Console.ReadLine(),out int studentID);
            var found=StudentRepository.Search(studentID);
            if (found)
            {
                Console.WriteLine("Enter Exam ID :");
                int.TryParse(Console.ReadLine(),out int examId);
                Console.WriteLine("Enter Score: "); 
                int.TryParse(Console.ReadLine(),out int _score);
                int id = resultrepo.assignID();
                var result = new Result(id,studentID,examId,_score);
                resultrepo.AddMember(result);
                Console.WriteLine($"Result added with ID:{result.id}");
            }
            else
            {
                Console.WriteLine("Student not found");
                
            }
          
        }
        catch (Exception exp)
        {
            Console.WriteLine($" Error Adding Result{exp.Message}");
            
        }
       
        
        
    }



    public static void AddExam()
    {
        try
        {
            Console.Write("Enter Subject :");
            string Sub = Console.ReadLine();
            Console.Write(" Date :");
            DateTime.TryParse(Console.ReadLine(), out DateTime date1);
            int id = examrepo.assignID();
            var exam = new Exam(id, Sub, date1);
            examrepo.AddMember(exam);
            Console.WriteLine($"Subject added with ID: {exam.id}");
        }
        catch (Exception exp)
        {
            Console.WriteLine($" Error Adding Exam{exp.Message}");

        }

    }

    public  static void display()
    {
        try
        {
            int subChoice=0;
            do
            {
                Console.WriteLine("1. Display All Students | 2. Search for student| 3. Sort by GPA");
                Console.Write("Enter sub-choice: ");
            } while (!int.TryParse(Console.ReadLine(), out subChoice) || subChoice <= 0 || subChoice > 3);
            if (subChoice == 1)
            {
                studentrepo.GetAll();
    
            }
            else if (subChoice == 2)
            {
                Console.Write("Search by ID : ");
                bool r= int.TryParse(Console.ReadLine(),out int criteria );
                studentrepo.GetById(criteria);
    
            }
            else if (subChoice == 3)
            {
                resultrepo.CalculateAndSaveGPAForStudents();
                studentrepo.ArrangeAndPrintByGPA();

            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error Occured please try Again. {e.Message}");
        }
        
    
    }

    public static void LoadData()
    {
        try
        {
           
            examrepo.LoadFromFile(efilepath);
            studentrepo.LoadFromFile(sfilepath);
            teacherrepo.LoadFromFile(tfilepath);
            resultrepo.LoadFromFile(rfilepath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Loading Data failed. {ex.Message}");
        }
        
    }

    public static void SaveData()
    {
        try
        {
        studentrepo.SaveToFile(sfilepath);
        teacherrepo.SaveToFile(tfilepath);
        resultrepo.SaveToFile(rfilepath);
        examrepo.SaveToFile(efilepath);
        Console.WriteLine("Data Saved Successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Saving Data failed. {ex.Message}");
        }
    }

    public static void Arrange()
    {
        resultrepo.ArrangeResults();
    }

    public static void DisplayStudentGrades()
    {
        resultrepo.DisplayScores();
    }

    

}