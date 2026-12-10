using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.EF;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers;

public class StudentController : Controller
{
    private readonly StudentDbContext _context;

    public StudentController(StudentDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var std = _context.Students.ToList();
        return View(std);
    }

    public IActionResult Details(int id)
    {
        var student = _context.Students.FirstOrDefault(s => s.StudentId == id);
        return View(student);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Student student)
    {
        if (ModelState.IsValid)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View();
    }

    public IActionResult Edit(int id)
    {
        var std = _context.Students.FirstOrDefault(s => s.StudentId == id);
        return View(std);
    }

    [HttpPost]
    public IActionResult Edit(int id, Student student)
    {
        var std = _context.Students.FirstOrDefault(s => s.StudentId == id);
        if (ModelState.IsValid)
        {
            std.StudentId = id;
            std.StudentName = student.StudentName;
            std.Email =  student.Email;
            std.Department = student.Department;
            std.CreditCompleted = student.CreditCompleted;
            std.CGPA = student.CGPA;
            std.AdmissionDate = student.AdmissionDate;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        return View();
    }

    public IActionResult Delete(int id)
    {
        var std = _context.Students.FirstOrDefault(s => s.StudentId == id);
        if (std == null)
        {
            return NotFound();
        }
        return View(std);
    }

    [HttpPost]
    public IActionResult Delete(int id, Student student)
    {
        var std = _context.Students.FirstOrDefault(s => s.StudentId == id);
        if (std == null)
        {
            return NotFound();
        }
        _context.Students.Remove(std);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}