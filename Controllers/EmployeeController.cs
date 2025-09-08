using Employee_Assignment.Data;
using Employee_Assignment.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Employee_Assignment.Controllers
{
    public class EmployeeController : Controller
    {

        private readonly EmployeeDBContext _context;

        public EmployeeController(EmployeeDBContext context)
        {
            _context = context;
        }

        // Method to get employees records from Database
        public async Task<IActionResult> Index()
        {
            var e = _context.Employees.Include("departments");

            return View(e);
        }


        //Method to add an employee
        public IActionResult AddEmp()
        {
            loaddepartment();
            return View();
        }
        [NonAction ]
        //method to fill the combo box with department name not id
        private void loaddepartment()

        { 
            var department = _context.departments.ToList();
            ViewBag.departments = new SelectList(department, "DepartmentID", "Name");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddEmp(Employee student)
        {

            _context.Employees.Add(student);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");


        }





        //Method to update employee
        public IActionResult UpdateEmp(int? ID)
        {
            loaddepartment();//calling the method loaddepartment 
            if (ID == null || ID == 0)
            {
                return NotFound();
            }
            var obj = _context.Employees.Find(ID);
            if (obj == null)
            {
                return NotFound();
            }

            return View(obj);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateEmp(int id, Employee student)
        {

            try
            {


                _context.Employees.Update(student);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");

            }
            catch (DbUpdateException)
            {
                //exception for when the variable is no updated
                ModelState.AddModelError("", "Unable to update changes. " );
            }

            return RedirectToAction("Index");



            }

            // method to delete employee
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Employees == null)
            {
                return NotFound();
            }

            var emp = await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.EmployeeID == id);
            if (emp == null)
            {
                return NotFound();
            }

            return View(emp);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {

            var emp = await _context.Employees.FindAsync(id);
            if (emp == null)
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Employees.Remove(emp);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            catch (DbUpdateException ex)
            {
                ViewData["Fail"] = "Something went wrong";
            }


            return View(emp);
        }


    }
}
