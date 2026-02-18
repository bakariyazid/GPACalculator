using CGPACalculator.Models.Enums;

namespace CGPACalculator.Models
{
    public static class GradeExtension
    {
        public static double GetGradePoint(this Grade grade)
        {
            return grade switch
            {
                Grade.A =>4.0,
                Grade.AB =>3.5,
                Grade.B =>3.25,
                Grade.BC =>3.0,
                Grade.C =>2.75,
                Grade.CD =>2.50,
                Grade.D =>2.25,
                Grade.E =>2.0,
                Grade.F =>0.00,
                _ => throw new ArgumentOutOfRangeException(nameof(grade), grade, null)
            };
        }
    }
}