using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using UniversityStudentManagement.Models;

namespace UniversityStudentManagement.Controllers;

public class StudentController : Controller
{
    private readonly AppDbContext _context;
    public StudentController(AppDbContext context)
    {
        this._context = context;
    }

    public IActionResult Index()
    {
        
        var student = _context.Students
            .OrderByDescending(student => student.id)
            .ToList();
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

    public IActionResult Update(int id)
    {
        var student = _context.Students.FirstOrDefault(s => s.id == id);
        if (student == null)
        {
            return NotFound();
        }
        return View(student);
    }

    [HttpPost]
    public IActionResult Update(int id, Student student)
    {
        var sdt = _context.Students.FirstOrDefault(s => s.id == id);
        if (sdt == null)
        {
            return NotFound();  
        }

        if (ModelState.IsValid)
        {
            sdt.name = student.name;
            sdt.department = student.department;
            sdt.credit_completed = student.credit_completed;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View();
    }

    public IActionResult Delete(int id)
    {
        var student = _context.Students.FirstOrDefault(s => s.id == id);
        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    [HttpPost]
    public IActionResult Remove(int id, Student student)
    {
        var std = _context.Students.FirstOrDefault(s => s.id == id);
        if (std == null)
        {
            return NotFound();
        }
        _context.Students.Remove(std);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}