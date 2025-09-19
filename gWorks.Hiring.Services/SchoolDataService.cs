using gWorks.Hiring.Data;
using gWorks.Hiring.Data.Entities;
using gWorks.Hiring.Services.Models;

namespace gWorks.Hiring.Services
{
    public class SchoolDataService : ISchoolDataService
    {
        private readonly IRepository<Student> _studentRepository;
        private readonly IRepository<Classroom> _classroomRepository;

        public SchoolDataService(IRepository<Student> studentRepository, IRepository<Classroom> classroomRepository)
        {
            _studentRepository = studentRepository ?? throw new ArgumentNullException(nameof(studentRepository));
            _classroomRepository = classroomRepository ?? throw new ArgumentNullException(nameof(classroomRepository));
        }

        public int GetStudentCount()
        {
            return _studentRepository.Query.Count();
        }

        public int GetAverageClassSize()
        {
            var classrooms = _classroomRepository.Query.ToList();
            if (!classrooms.Any()) return 0;

            // Sum up all students in all classes for all classrooms
            int totalStudents = classrooms
                .SelectMany(c => c.InstructedClasses)
                .SelectMany(ic => ic.Students)
                .Count();

            int totalClasses = classrooms
                .SelectMany(c => c.InstructedClasses)
                .Count();

            if (totalClasses == 0) return 0;

            return (int)Math.Round((double)totalStudents / totalClasses, MidpointRounding.AwayFromZero);
        }

        public StudentScheduleDTO GetStudentSchedule(int studentId)
        {
            var student = _studentRepository.GetById(studentId);
            if (student == null) return null;

            // Simulated schedule data (replace with real repository logic)
            var scheduleItems = new List<ScheduleItem>
            {
                new ScheduleItem { CourseName = "Math", DayOfWeek = DayOfWeek.Monday, StartTime = DateTime.Today.AddHours(9), EndTime = DateTime.Today.AddHours(10) }, //9AM - 10AM
                new ScheduleItem { CourseName = "Science", DayOfWeek = DayOfWeek.Monday, StartTime = DateTime.Today.AddHours(10), EndTime = DateTime.Today.AddHours(11) }, //10AM - 11AM
                new ScheduleItem { CourseName = "History", DayOfWeek = DayOfWeek.Tuesday, StartTime = DateTime.Today.AddHours(9), EndTime = DateTime.Today.AddHours(10) } //9AM - 10AM
            };

            return new StudentScheduleDTO
            {
                StudentId = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                Schedule = scheduleItems.OrderBy(s => s).ToList() // Sort by DayOfWeek and StartTime
            };
        }

    }
}