using WebAPI_Core_CollectionCRUD_Demo.Models;

namespace WebAPI_Core_CollectionCRUD_Demo.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private static List<Student> _students = new List<Student>
        {
            new Student{StudentId = 1, Name="Varshitha", Course="IT"},
            new Student{StudentId = 2, Name="Rajeswari", Course="CSE"},
            new Student{StudentId = 3, Name="Vasanth", Course="AIML"},
            new Student{StudentId = 4, Name="Anupama", Course="CSBS"},
        };
        public List<Student> GetAllStudents()
        {
            return _students;
        }

        public Student GetStudentById(int studentId)
        {
            Student student = _students.FirstOrDefault(s => s.StudentId == studentId);
            return student;
        }

        public void AddStudent(Student student)
        {
            _students.Add(student);
        }

        public void UpdateStudent(Student student)
        {
            Student existing = GetStudentById(student.StudentId);
            if (existing!=null)
            {
                existing.Name = student.Name;
                existing.Course = student.Course;
            }
        }

        public void UpdateCourse(int studentId, string course)
        {
            Student student = GetStudentById(studentId);
            if (student != null)
            {
                student.Course = course;
            }
        }

        public void DeleteStudent(int studentId)
        {
            Student student = GetStudentById(studentId);
            if(student!=null)
            {
                _students.Remove(student);
            }
        }
    }
}
