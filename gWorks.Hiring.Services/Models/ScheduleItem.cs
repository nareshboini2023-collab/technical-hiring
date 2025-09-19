namespace gWorks.Hiring.Services.Models
{
    public class ScheduleItem : IComparable<ScheduleItem>
    {
        public string? CourseName { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public int CompareTo(ScheduleItem other)
        {
            int dayCompare = this.DayOfWeek.CompareTo(other.DayOfWeek);
            return dayCompare != 0 ? dayCompare : this.StartTime.CompareTo(other.StartTime);
        }
    }
}
