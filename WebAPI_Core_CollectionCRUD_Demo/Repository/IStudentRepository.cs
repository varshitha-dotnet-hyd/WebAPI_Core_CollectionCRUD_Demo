using WebAPI_Core_CollectionCRUD_Demo.Models;

namespace WebAPI_Core_CollectionCRUD_Demo.Repository
{
    public interface IStudentRepository
    {
        List<Student> GetAllStudents();
        Student GetStudentById(int studentId);
        void AddStudent(Student student);
        void UpdateStudent(Student student);
        void UpdateCourse(int studentId, string course);
        void DeleteStudent(int studentId);
    }
}
