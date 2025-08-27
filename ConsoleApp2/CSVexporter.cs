namespace ConsoleApp2;
using System.Text;
using System.Text.Json;



public class CSVExporter
{
    private static string efilepath = "Exams.json";
    private static string sfilepath = "Students.json";
    private static string tfilepath = "Teachers.json";
    private static string rfilepath = "Results.json";

    public static void ExportDataToCSV()
    {
        try
        {
            Console.WriteLine("Export Options:");
            Console.WriteLine("1. Export Students");
            Console.WriteLine("2. Export Teachers");
            Console.WriteLine("3. Export Exams");
            Console.WriteLine("4. Export Results");
            Console.WriteLine("5. Export All Data");
            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > 5)
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            Directory.CreateDirectory("./Data/CSV");

            switch (choice)
            {
                case 1:
                    ExportStudentsToCSV("./Data/CSV/Students.csv");
                    break;
                case 2:
                    ExportTeachersToCSV("./Data/CSV/Teachers.csv");
                    break;
                case 3:
                    ExportExamsToCSV("./Data/CSV/Exams.csv");
                    break;
                case 4:
                    ExportResultsToCSV("./Data/CSV/Results.csv");
                    break;
                case 5:
                    ExportStudentsToCSV("./Data/CSV/Students.csv");
                    ExportTeachersToCSV("./Data/CSV/Teachers.csv");
                    ExportExamsToCSV("./Data/CSV/Exams.csv");
                    ExportResultsToCSV("./Data/CSV/Results.csv");
                    Console.WriteLine("All data exported successfully!");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error exporting to CSV: {ex.Message}");
        }
    }

    private static void ExportStudentsToCSV(string filePath)
    {
        try
        {
            if (!File.Exists(sfilepath))
            {
                Console.WriteLine("No students data file found.");
                return;
            }

            var students = JsonSerializer.Deserialize<List<Student>>(File.ReadAllText(sfilepath));
            if (students == null || !students.Any())
            {
                Console.WriteLine("No students data to export.");
                return;
            }

            var csv = new StringBuilder();
            csv.AppendLine("ID,Name,Email,Level,GPA");

            foreach (var student in students)
            {
                csv.AppendLine($"{student.id},{EscapeCSVField(student.name)},{EscapeCSVField(student.email)},{student.level},{student.gpa}");
            }

            File.WriteAllText(filePath, csv.ToString());
            Console.WriteLine($"Students exported to {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error exporting students: {ex.Message}");
        }
    }

    private static void ExportTeachersToCSV(string filePath)
    {
        try
        {
            if (!File.Exists(tfilepath))
            {
                Console.WriteLine("No teachers data file found.");
                return;
            }

            var teachers = JsonSerializer.Deserialize<List<Teacher>>(File.ReadAllText(tfilepath));
            if (teachers == null || !teachers.Any())
            {
                Console.WriteLine("No teachers data to export.");
                return;
            }

            var csv = new StringBuilder();
            csv.AppendLine("ID,Name,Email,Subject");

            foreach (var teacher in teachers)
            {
                csv.AppendLine($"{teacher.id},{EscapeCSVField(teacher.name)},{EscapeCSVField(teacher.email)},{teacher.subject}");
            }

            File.WriteAllText(filePath, csv.ToString());
            Console.WriteLine($"Teachers exported to {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error exporting teachers: {ex.Message}");
        }
    }

    private static void ExportExamsToCSV(string filePath)
    {
        try
        {
            if (!File.Exists(efilepath))
            {
                Console.WriteLine("No exams data file found.");
                return;
            }

            var exams = JsonSerializer.Deserialize<List<Exam>>(File.ReadAllText(efilepath));
            if (exams == null || !exams.Any())
            {
                Console.WriteLine("No exams data to export.");
                return;
            }

            var csv = new StringBuilder();
            csv.AppendLine("ID,Subject,Date");

            foreach (var exam in exams)
            {
                csv.AppendLine($"{exam.id},{exam.subject},{exam.Date}");
            }

            File.WriteAllText(filePath, csv.ToString());
            Console.WriteLine($"Exams exported to {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error exporting exams: {ex.Message}");
        }
    }

    private static void ExportResultsToCSV(string filePath)
    {
        try
        {
            if (!File.Exists(rfilepath))
            {
                Console.WriteLine("No results data file found.");
                return;
            }

            var results = JsonSerializer.Deserialize<List<Result>>(File.ReadAllText(rfilepath));
            if (results == null || !results.Any())
            {
                Console.WriteLine("No results data to export.");
                return;
            }

            var csv = new StringBuilder();
            csv.AppendLine("ID,StudentID,ExamID,Score");

            foreach (var result in results)
            {
                csv.AppendLine($"{result.id},{result.studentId},{result.examId},{result.score}");
            }

            File.WriteAllText(filePath, csv.ToString());
            Console.WriteLine($"Results exported to {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error exporting results: {ex.Message}");
        }
    }

    private static string EscapeCSVField(string field)
    {
        if (string.IsNullOrEmpty(field))
            return "";

        // If field contains comma, quote, or newline, wrap in quotes and escape quotes
        if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
        {
            return $"\"{field.Replace("\"", "\"\"")}\"";
        }

        return field;
    }
}