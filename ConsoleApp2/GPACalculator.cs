namespace ConsoleApp2;

public static class GpaCalculator
{
    // Convert score (0-100) to grade point (4.0 scale)
    public static double GetGradePoint(double score)
    {
        if (score >= 90) return 4.0;
        if (score >= 85) return 3.7;
        if (score >= 80) return 3.3;
        if (score >= 75) return 3.0;
        if (score >= 70) return 2.7;
        if (score >= 65) return 2.3;
        if (score >= 60) return 2.0;
        return 0.0; // fail
    }

    // Calculate GPA for a student's results
    public static double CalculateGpa(List<Result> results)
    {
        double totalPoints = 0;
        double totalCredits = 0;

        foreach (var result in results)
        {
            double gradePoint = GetGradePoint(result.score);
            totalPoints += gradePoint * 3;
            totalCredits += 3;
        }

        return totalCredits == 0 ? 0 : totalPoints / totalCredits;
    }
}