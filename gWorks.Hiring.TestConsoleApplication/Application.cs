using gWorks.Hiring.Services;

namespace gWorks.Hiring.TestConsoleApplication;

public class Application
{
    private readonly ISchoolDataSeedService _schoolDataSeedService;
    private readonly ISchoolDataService _schoolDataService;

    public Application(ISchoolDataSeedService schoolDataSeedService, ISchoolDataService schoolDataService)
    {
        _schoolDataSeedService = schoolDataSeedService;
        _schoolDataService = schoolDataService;
    }

    public async Task Run()
    {
        await _schoolDataSeedService.SeedData();

        // Output student count and average class size
        Console.WriteLine($"Student Count: {_schoolDataService.GetStudentCount()}");
        Console.WriteLine($"Average Class Size: {_schoolDataService.GetAverageClassSize()}");

        // Output a student's schedule
        var schedule = _schoolDataService.GetStudentSchedule(1);
        if (schedule != null)
        {
            Console.WriteLine($"Schedule for {schedule.FirstName} {schedule.LastName}:");
            foreach (var item in schedule.Schedule)
            {
                Console.WriteLine($"{item.DayOfWeek}: {item.CourseName} {item.StartTime:t}-{item.EndTime:t}");
            }
        }
    }
}