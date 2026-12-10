
using EmployeeManagement.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;

namespace EmployeeManagement.Web.Controllers;

[Authorize]
public class LeaveRequestsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public LeaveRequestsController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    // GET: /LeaveRequests
    // GET: /LeaveRequests?status=Pending

    public async Task<IActionResult> Index(string? status)
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        bool isAdminOrHr =
            User.IsInRole("Admin") || User.IsInRole("HR");

        try
        {
            string url;

            if (!isAdminOrHr)
            {
                // Employees can view only their own leave history.
                url = "api/leaverequests/mine";
            }
            else
            {
                // Admin and HR can view all leave requests.
                url = string.IsNullOrWhiteSpace(status)
                    ? "api/leaverequests"
                    : $"api/leaverequests/status/{Uri.EscapeDataString(status)}";
            }

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    await response.Content.ReadAsStringAsync();

                return View(new List<LeaveRequestViewModel>());
            }

            var requests =
                await response.Content.ReadFromJsonAsync<
                    List<LeaveRequestViewModel>>();

            ViewBag.SelectedStatus = status;

            return View(
                requests ?? new List<LeaveRequestViewModel>());
        }
        catch (HttpRequestException)
        {
            ViewBag.Error =
                "Unable to connect to Employee API.";

            return View(new List<LeaveRequestViewModel>());
        }
    }


    // GET: /LeaveRequests/Create
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new LeaveRequestCreateViewModel();

        bool isAdminOrHr =
            User.IsInRole("Admin") || User.IsInRole("HR");

        if (isAdminOrHr)
        {
            var loaded = await LoadEmployeesAsync(model);

            if (!loaded)
            {
                ViewBag.Error =
                    "Unable to load employees from Employee API.";
            }
        }

        return View(model);
    }

    // POST: /LeaveRequests/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        LeaveRequestCreateViewModel model)
    {
        bool isAdminOrHr =
    User.IsInRole("Admin") || User.IsInRole("HR");

        if (!isAdminOrHr)
        {
            model.EmployeeId = 0;
        }
        if (model.EndDate.Date < model.StartDate.Date)
        {
            ModelState.AddModelError(
                nameof(model.EndDate),
                "End date cannot be earlier than start date.");
        }

        if (!ModelState.IsValid)
        {
            await LoadEmployeesAsync(model);
            return View(model);
        }

        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var request = new
            {
                employeeId = model.EmployeeId,
                startDate = model.StartDate.Date,
                endDate = model.EndDate.Date,
                reason = model.Reason
            };

            var response = await client.PostAsJsonAsync(
                "api/leaverequests",
                request);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] =
                    "Leave application submitted successfully.";

                return RedirectToAction(nameof(Index));
            }

            var error = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                string.Empty,
                $"Unable to submit leave application. {error}");

            await LoadEmployeesAsync(model);

            return View(model);
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "Unable to connect to Employee API.";

            await LoadEmployeesAsync(model);

            return View(model);
        }
    }

    // GET: /LeaveRequests/Approve/{id} is not used.
    // Approval is performed through POST.
    [Authorize(Roles = "Admin,HR")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var response = await client.PutAsync(
                $"api/leaverequests/approve/{id}", null);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] =
                    "Leave request approved successfully.";
            }
            else
            {
                TempData["Error"] =
                    await response.Content.ReadAsStringAsync();
            }
        }
        catch (HttpRequestException)
        {
            TempData["Error"] =
                "Unable to connect to Employee API.";
        }

        return RedirectToAction(nameof(Index), new { status = "Pending" });
    }

    // POST: /LeaveRequests/Reject/{id}
    [Authorize(Roles = "Admin,HR")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var response = await client.PutAsync(
                $"api/leaverequests/reject/{id}", null);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] =
                    "Leave request rejected successfully.";
            }
            else
            {
                TempData["Error"] =
                    await response.Content.ReadAsStringAsync();
            }
        }
        catch (HttpRequestException)
        {
            TempData["Error"] =
                "Unable to connect to Employee API.";
        }

        return RedirectToAction(nameof(Index), new { status = "Pending" });
    }

    // Load employees for dropdown
    private async Task<bool> LoadEmployeesAsync(
        LeaveRequestCreateViewModel model)
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var employees =
                await client.GetFromJsonAsync<List<EmployeeViewModel>>(
                    "api/employees");

            model.Employees =
                employees ?? new List<EmployeeViewModel>();

            return true;
        }
        catch (HttpRequestException)
        {
            model.Employees = new List<EmployeeViewModel>();
            return false;
        }
    }
}
