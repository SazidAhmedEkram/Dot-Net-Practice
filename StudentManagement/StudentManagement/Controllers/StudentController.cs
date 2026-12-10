using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;


namespace StudentManagement.Controllers;
[Route("University")]
public class StudentController : Controller
{
    [Route("AIUBIAN")]
    public IActionResult Index()
    {
        Student[] students = new Student[5];
        for (int i = 0; i < students.Length; i++)
        {
            students[i] = new Student
                   {
                       id = i + 1,
                       name = $"Student {i + 1}",
                       dept = $"Department {i + 1}"
                   };
        }
        Console.WriteLine($"Students created: {students.Length}");
        return View("Index", model: students);

    }
    [Route("Details")]
    public IActionResult Details()
    {
        return View();
    }
}
