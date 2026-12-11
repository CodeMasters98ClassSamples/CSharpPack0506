using CSharpPack0506.DataLayer.DbContexts;
using CSharpPack0506.DataLayer.Models;
using CSharpPack0506.DataLayer.Repositories.Abstract;

namespace CSharpPack0506.DataLayer.Repositories.Concrete;

/// <summary>
/// USE CODE FIRST APPROACH
/// </summary>
public class CodeFirst_StudentRepository : IStudentRepository
{
    public List<Student> GetAll()
    {
        using var db = new AppDbContext();
        //LINQ
        // ORM -> 1- Transalte
        List<Student> students = db.Students.ToList(); // select * from student
        return students;
    }

    public Student? GetById(int id)
    {
        using var db = new AppDbContext();
        Student? student = db.Students.FirstOrDefault(s => s.Id == id);
        return student;

    }

    public bool HardDelete(int id)
    {
        using var db = new AppDbContext();
        Student? student = db.Students.FirstOrDefault(s => s.Id == id);
        if (student is null)
            return false;

        db.Remove(student);
        var result = db.SaveChanges();
        return result > 0;
    }

    public bool Insert(Student student)
    {
        using var db = new AppDbContext();

        db.Students.Add(student);
        var result = db.SaveChanges();
        return result > 0;
    }

    public bool SoftDelete(int id)
    {
        using var db = new AppDbContext();
        Student? student = db.Students.FirstOrDefault(s => s.Id == id);
        if (student is null)
            return false;

        student.IsDeleted = true;
        var result = db.SaveChanges();
        return result > 0;
    }

    public List<Student> GetByCondition(string name = null, string lastName = null, string mobileNumber = null)
    {
        using var db = new AppDbContext();
        var students = db.Students
            .Where(x => !x.IsDeleted && 
            (name.Contains(x.Name) || lastName.Contains(x.LastName) || mobileNumber.Contains(x.MobileNumber)))
            .ToList();
        return students;
    }

    public bool Update(Student student)
    {
        using var db = new AppDbContext();
        Student? studentFromDb = db.Students.FirstOrDefault(s => s.Id == student.Id);
        if (student is null)
            return false;

        studentFromDb.Name = student.Name;
        studentFromDb.LastDocument = student.LastDocument;
        studentFromDb.MobileNumber = student.MobileNumber;
        studentFromDb.NationalCode = student.NationalCode;
        studentFromDb.LastName = student.LastName;
        var result = db.SaveChanges();
        return result > 0;
    }
}
