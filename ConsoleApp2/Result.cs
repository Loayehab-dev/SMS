namespace ConsoleApp2;

public class Result
{
    private int Id;
    private int StudentId;
    private int ExamId;
    private double Score;
    public Result(int Id,int studentId, int examId, double score)
    {
        if (studentId <= 0) throw new ArgumentException("Student ID must be positive.");
        if (examId <= 0) throw new ArgumentException("Exam ID must be positive.");
        if (score < 0 || score > 100) throw new ArgumentException("Score must be between 0 and 100.");
        this.StudentId = studentId;
        this.ExamId = examId;
        this.Score = score;
        this.Id = Id;
    }

    public int id
    {
        get => Id; 
        protected set => Id = value;
    }

    public int studentId
    {
        get => StudentId;
        set => StudentId = value > 0 ? value : throw new ArgumentException("Student ID must be positive.");
    }
    public int examId { 
        get => ExamId; 
        set => ExamId = value > 0 ? value : throw new ArgumentException("Exam ID must be positive."); }

    public double score
    {
        get => Score;
        set => Score = (value >= 0 && value <= 100) ? value : throw new ArgumentException("Score must be between 0 and 100.");
    }

    public override string ToString()
    {
        return $"studentId: {StudentId}, examId: {ExamId}, score: {Score}";
    }
}
