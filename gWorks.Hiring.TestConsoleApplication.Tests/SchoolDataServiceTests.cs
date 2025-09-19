using gWorks.Hiring.Data;
using gWorks.Hiring.Data.Entities;
using gWorks.Hiring.Services;
using Moq;
using NUnit.Framework;

namespace gWorks.Hiring.TestConsoleApplication.Tests
{
    [TestFixture]
    public class SchoolDataServiceTests
    {
        private Mock<IRepository<Student>> _mockStudentRepo = null!;
        private Mock<IRepository<Classroom>> _mockClassroomRepo = null!;
        private SchoolDataService _service = null!;

        [SetUp]
        public void Setup()
        {
            _mockStudentRepo = new Mock<IRepository<Student>>();
            _mockClassroomRepo = new Mock<IRepository<Classroom>>();
            _service = new SchoolDataService(_mockStudentRepo.Object, _mockClassroomRepo.Object);
        }

        [Test]
        public void GetStudentCount_ReturnsCorrectCount()
        {
            var students = new List<Student>
            {
                new Student { Id = 1, FirstName = "A", LastName = "B", Email = "a@b.com" },
                new Student { Id = 2, FirstName = "C", LastName = "D", Email = "c@d.com" }
            }.AsQueryable();

            _mockStudentRepo.Setup(r => r.Query).Returns(students);

            var count = _service.GetStudentCount();

            Assert.That(count, Is.EqualTo(2));
        }

        [Test]
        public void GetAverageClassSize_ReturnsAverage()
        {
            var classrooms = new List<Classroom>
            {
                new Classroom { Id = 1, Name = "Room 1", InstructedClasses = new List<InstructedClass>
                    {
                        new InstructedClass { Id = 1, ClassName = "Math", ClassroomId = 1, Classroom = null!, ClassPeriodId = 1, ClassPeriod = null!, Students = new List<InstructedClassStudent>
                            {
                                new InstructedClassStudent { StudentId = 1, Student = null!, InstructedClassId = 1, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 2, Student = null!, InstructedClassId = 1, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 3, Student = null!, InstructedClassId = 1, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 4, Student = null!, InstructedClassId = 1, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 5, Student = null!, InstructedClassId = 1, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 6, Student = null!, InstructedClassId = 1, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 7, Student = null!, InstructedClassId = 1, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 8, Student = null!, InstructedClassId = 1, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 9, Student = null!, InstructedClassId = 1, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 10, Student = null!, InstructedClassId = 1, InstructedClass = null! }
                            }
                        }
                    }
                },
                new Classroom { Id = 2, Name = "Room 2", InstructedClasses = new List<InstructedClass>
                    {
                        new InstructedClass { Id = 2, ClassName = "Science", ClassroomId = 2, Classroom = null!, ClassPeriodId = 2, ClassPeriod = null!, Students = new List<InstructedClassStudent>
                            {
                                new InstructedClassStudent { StudentId = 11, Student = null!, InstructedClassId = 2, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 12, Student = null!, InstructedClassId = 2, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 13, Student = null!, InstructedClassId = 2, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 14, Student = null!, InstructedClassId = 2, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 15, Student = null!, InstructedClassId = 2, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 16, Student = null!, InstructedClassId = 2, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 17, Student = null!, InstructedClassId = 2, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 18, Student = null!, InstructedClassId = 2, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 19, Student = null!, InstructedClassId = 2, InstructedClass = null! },
                                new InstructedClassStudent { StudentId = 20, Student = null!, InstructedClassId = 2, InstructedClass = null! }
                            }
                        }
                    }
                }
            }.AsQueryable();

            _mockClassroomRepo.Setup(r => r.Query).Returns(classrooms);

            var avg = _service.GetAverageClassSize();

            Assert.That(avg, Is.EqualTo(10));
        }

        [Test]
        public void GetAverageClassSize_NoClassrooms_ReturnsZero()
        {
            _mockClassroomRepo.Setup(r => r.Query).Returns(new List<Classroom>().AsQueryable());

            var avg = _service.GetAverageClassSize();

            Assert.That(avg, Is.EqualTo(0));
        }

        [Test]
        public void GetStudentSchedule_StudentExists_ReturnsSchedule()
        {
            var student = new Student { Id = 1, FirstName = "Test", LastName = "Student", Email = "test@student.com", InstructedClasses = new List<InstructedClassStudent>() };
            _mockStudentRepo.Setup(r => r.GetById(1)).Returns(student);

            var result = _service.GetStudentSchedule(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.StudentId, Is.EqualTo(1));
            Assert.That(result.FirstName, Is.EqualTo("Test"));
            Assert.That(result.LastName, Is.EqualTo("Student"));
            Assert.That(result.Email, Is.EqualTo("test@student.com"));
            Assert.That(result.Schedule, Is.Not.Empty);
            Assert.That(result.Schedule, Is.Ordered.By("DayOfWeek").Then.By("StartTime"));
        }

        [Test]
        public void GetStudentSchedule_StudentDoesNotExist_ReturnsNull()
        {
            _mockStudentRepo.Setup(r => r.GetById(It.IsAny<int>())).Returns((Student?)null);

            var result = _service.GetStudentSchedule(999);

            Assert.That(result, Is.Null);
        }
    }
}