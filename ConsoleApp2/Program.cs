using System.Text.Json.Serialization;
namespace ConsoleApp2;
internal class Program
{
    
    static void Main(string[] args)
    {
        UI.FetchData();
        UI.Smile();
        int choice;

        while (true)
        {
   
            UI.PrintMenu();
            do
            {
                Console.Write("Enter choice: ");
            } while (!int.TryParse(Console.ReadLine(), out choice) || choice <= 0);
    
            switch (choice)
            {
                case 1:
                    UI.AddStudent(); 
                    break;
                case 2:
                    UI.AddTeacher();
                    break;
                case 3: // Add Exam
                    UI.AddExam();
                    break;
                case 4: // Record Exam Result
                    UI.AddResult();
                    break;
                case 5: // Display/Search/Sort Students
                    UI.display();
                    break;
                case 6: // Display Student Grades
                    UI.DisplayStudentGrades();
                    break;
            
                case 7: // Top 3 Students by Subject
                    UI.Arrange();
                    break;
            
                case 8: // Save Data to JSON
                    UI.SaveData();
                    break;
                case 9: // Load Data from JSON
                    UI.LoadData();
                    Console.WriteLine("Data loaded from JSON files!");
                    break;

                case 10: CSVExporter.ExportDataToCSV();
                        break;

                case 11: // Exit
                    return;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
    

        }
    }
}
