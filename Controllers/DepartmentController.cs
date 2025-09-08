using Employee_Assignment.Data;
using Employee_Assignment.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Employee_Assignment.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly EmployeeDBContext _Context;

        public DepartmentController(EmployeeDBContext Context)
        {
            _Context = Context;
        }

        //Method to display the information that is in the database
        public IActionResult Index()
        {

            IEnumerable<Department> objDep = _Context.departments;
            return View(objDep);
        }

        //Add Department
        public IActionResult AddDep()
        {

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddDep(Department department)
        {
            if (ModelState.IsValid)
            {
                _Context.departments.Add(department);
                _Context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(department);
        }

        //Update Department
        public IActionResult UpdateDep(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            var categoryFromDb = _Context.departments.Find(id);

            if (categoryFromDb == null)
            {
                return NotFound();
            }
            return View(categoryFromDb);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateDep(Department department)
        {
            
            if (ModelState.IsValid)
            {
                _Context.departments.Update(department);
                _Context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(department);
        }


        //Delete department
        public async Task<IActionResult> DeleteDep(int? id)
        {
            if (id == null || _Context.departments == null)
            {
                return NotFound();
            }

            var dep = await _Context.departments
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.DepartmentID == id);
            if (dep == null)
            {
                return NotFound();
            }

            return View(dep);
        }

       
        [HttpPost, ActionName("DeleteDep")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {

            var dep = await _Context.departments.FindAsync(id);
            if (dep == null)
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _Context.departments.Remove(dep);
                await _Context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            catch (DbUpdateException ex)
            {
                ViewData["Fail"] = "Something went wrong";
            }


            return View(dep);
        }

    }
}

