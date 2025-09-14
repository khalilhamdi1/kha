using Microsoft.EntityFrameworkCore;
using Projet.Data; // Ensure this points to your Employee and DbContext classes
using Projet.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Projet.Repositories // It's good practice to put repositories in their own namespace
{
    public class EmployeeRepository
    {
        private readonly ApplicationDbContext _appDbContext;

        public EmployeeRepository(ApplicationDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        /// <summary>
        /// Adds a new employee to the database.
        /// </summary>
        public async Task AddEmployeeAsync(Employee employee)
        {
            await _appDbContext.Employees.AddAsync(employee);
            await _appDbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Retrieves all employees from the database.
        /// </summary>
        public async Task<List<Employee>> GetAllEmployeeAsync()
        {
            return await _appDbContext.Employees.ToListAsync();
        }

        /// <summary>
        /// Retrieves a single employee by their ID.
        /// </summary>
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _appDbContext.Employees.FindAsync(id);
        }

        /// <summary>
        /// Retrieves a single employee by their email address.
        /// </summary>
        public async Task<Employee?> GetEmployeeByEmailAsync(string email)
        {
            return await _appDbContext.Employees.FirstOrDefaultAsync(x => x.Email == email);
        }

        /// <summary>
        /// Checks if an email already exists in the database.
        /// </summary>
        public async Task<bool> DoesEmailExistAsync(string email)
        {
            return await _appDbContext.Employees.AnyAsync(x => x.Email == email);
        }

        /// <summary>
        /// Checks if any admin user exists in the database.
        /// </summary>
        public async Task<bool> DoesAnyAdminExistAsync()
        {
            return await _appDbContext.Employees.AnyAsync(e => e.IsAdmin);
        }

        /// <summary>
        /// Updates an existing employee's information.
        /// </summary>
        public async Task UpdateEmployeeAsync(int id, employeeCreateDto model)
        {
            var employeee = await _appDbContext.Employees.FindAsync(id);
            if (employeee == null)
            {
                throw new Exception("utilisateur not found");
            }
            employeee.Name = model.Name;
            employeee.Type_utilisateur = model.Type_utilisateur;
            employeee.Email = model.Email;
            employeee.Password = model.Password;
            employeee.nb_point = model.nb_point;
            await _appDbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Deletes an employee from the database by their ID.
        /// </summary>
        public async Task DeleteEmployeeAsync(int id)
        {
            var employee = await _appDbContext.Employees.FindAsync(id);
            if (employee == null)
            {
                throw new KeyNotFoundException("Utilisateur not found");
            }
            _appDbContext.Employees.Remove(employee);
            await _appDbContext.SaveChangesAsync();
        }
    }
}