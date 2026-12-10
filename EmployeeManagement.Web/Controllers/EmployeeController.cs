
using EmployeeManagement.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;

namespace EmployeeManagement.Web.Controllers;

[Authorize]
public class EmployeesController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public EmployeesController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    // GET: Employees




    public async Task<IActionResult> Index(
        string? searchTerm,
        int? departmentId,
        int pageNumber = 1)
    {
        const int pageSize = 10;

        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            // Load departments for the dropdown.
            var departments =
                await client.GetFromJsonAsync<List<DepartmentViewModel>>(
                    "api/departments");

            ViewBag.Departments =
                departments ?? new List<DepartmentViewModel>();

            // Build the paginated API URL.
            var apiUrl =
                $"api/employees/paged?pageNumber={pageNumber}" +
                $"&pageSize={pageSize}";

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                apiUrl +=
                    $"&searchTerm={Uri.EscapeDataString(searchTerm)}";
            }

            if (departmentId.HasValue && departmentId.Value > 0)
            {
                apiUrl += $"&departmentId={departmentId.Value}";
            }

            // Call the paginated API.
            var result =
                await client.GetFromJsonAsync<EmployeePagedResultViewModel>(
                    apiUrl);

            result ??= new EmployeePagedResultViewModel();

            // Send pagination information to the view.
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedDepartmentId = departmentId;
            ViewBag.PageNumber = result.PageNumber;
            ViewBag.PageSize = result.PageSize;
            ViewBag.TotalCount = result.TotalCount;
            ViewBag.TotalPages = result.TotalPages;

            return View(result.Employees);
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "Unable to connect to Employee API.";
            ViewBag.Departments = new List<DepartmentViewModel>();
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedDepartmentId = departmentId;
            ViewBag.PageNumber = pageNumber;
            ViewBag.TotalPages = 0;
            ViewBag.TotalCount = 0;

            return View(new List<EmployeeViewModel>());
        }
    }





    // GET: Employees/Create
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new EmployeeViewModel();

        try
        {
            await LoadDepartmentsAsync(model);
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "Unable to load departments from API.";
        }

        return View(model);
    }

    // POST: Employees/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmployeeViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync(model);
            return View(model);
        }

        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var response = await client.PostAsJsonAsync(
                "api/employees", model
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Employee created successfully!";
                return RedirectToAction(nameof(Index));
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                ModelState.AddModelError(
                    "Email", "This email already exists."
                );
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                ModelState.AddModelError(
                    "", "Invalid employee details or department."
                );
            }
            else
            {
                ModelState.AddModelError(
                    "", "Unable to create employee."
                );
            }
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(
                "", "Unable to connect to Employee API."
            );
        }

        await LoadDepartmentsAsync(model);
        return View(model);
    }

    // GET: Employees/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var response = await client.GetAsync($"api/employees/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode);

            var employee = await response.Content
                .ReadFromJsonAsync<EmployeeViewModel>();

            if (employee == null)
                return NotFound();

            await LoadDepartmentsAsync(employee);

            return View(employee);
        }
        catch (HttpRequestException)
        {
            return StatusCode(
                503, "Unable to connect to Employee API."
            );
        }
    }

    // POST: Employees/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id, EmployeeViewModel model)
    {
        if (id != model.EmployeeId)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync(model);
            return View(model);
        }

        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var response = await client.PutAsJsonAsync(
                $"api/employees/{id}", model
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Employee updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                ModelState.AddModelError(
                    "Email", "This email already exists."
                );
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                ModelState.AddModelError(
                    "", "Invalid employee details or department."
                );
            }
            else
            {
                ModelState.AddModelError(
                    "", "Unable to update employee."
                );
            }
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(
                "", "Unable to connect to Employee API."
            );
        }

        await LoadDepartmentsAsync(model);
        return View(model);
    }

    // GET: Employees/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var response = await client.GetAsync($"api/employees/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode);

            var employee = await response.Content
                .ReadFromJsonAsync<EmployeeViewModel>();

            if (employee == null)
                return NotFound();

            return View(employee);
        }
        catch (HttpRequestException)
        {
            return StatusCode(
                503, "Unable to connect to Employee API."
            );
        }
    }

    // POST: Employees/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var response = await client.DeleteAsync(
                $"api/employees/{id}"
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Employee deleted successfully!";
                return RedirectToAction(nameof(Index));
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            TempData["Error"] = "Unable to delete employee.";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Unable to connect to Employee API.";
        }

        return RedirectToAction(nameof(Index));
    }

    // Load departments for Create/Edit dropdown
    private async Task LoadDepartmentsAsync(EmployeeViewModel model)
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        model.Departments =
            await client.GetFromJsonAsync<List<DepartmentViewModel>>(
                "api/departments"
            ) ?? new List<DepartmentViewModel>();
    }
    public async Task<IActionResult> Details(int id)
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var response = await client.GetAsync($"api/employees/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            response.EnsureSuccessStatusCode();

            var employee =
                await response.Content.ReadFromJsonAsync<EmployeeViewModel>();

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }
        catch (HttpRequestException)
        {
            return StatusCode(
                503,
                "Unable to connect to Employee API. Please try again later."
            );
        }
    }
}
