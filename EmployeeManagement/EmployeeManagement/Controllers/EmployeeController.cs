using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers;

public class EmployeeController : Controller
{
    private readonly CompanyDbContext _context;

    public EmployeeController(CompanyDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var employees = _context.Employees
            .OrderBy(employee => employee.JoinedAt).ToList();
        return View(employees);
    }

    public IActionResult SeniorEmployees()
    {
        var seniorEmployees = _context.Employees
            .Where(employee => employee.ExperienceYears > 5)
            .OrderByDescending(employee => employee.Salary)
            .ToList();
        return View(seniorEmployees);
    }

    public IActionResult DepartmentAverage()
    {
        var departmentaverage = _context.Employees
            .GroupBy(employee => employee.Department)
            .Select(group => new DepartmentAverageViewModel
            {
                DepartmentName = group.Key,
                AverageSalary = group.Average(employee => employee.Salary),
            })
            .OrderByDescending(item => item.AverageSalary)
            .ToList();
        return View(departmentaverage);
    }

    public void HighestPaidPerDepratment()
    {
        var employees = _context.Employees.ToList();

        var departments = employees
            .Select(employee => employee.Department)
            .Distinct()
            .ToList();

        var highestPaidEmployees = new List<Employee>();

        foreach (var department in departments)
        {
            var departmentEmployee = employees
                .Where(employee => employee.Department == department)
                .ToList();

            var highestPaidEmployee = departmentEmployee
                .OrderByDescending(employee => employee.Salary)
                .FirstOrDefault();
            if (highestPaidEmployee != null)
            {
                highestPaidEmployees.Add(highestPaidEmployee);
            }

            return View(highestPaidEmployee);
        }
    }
}