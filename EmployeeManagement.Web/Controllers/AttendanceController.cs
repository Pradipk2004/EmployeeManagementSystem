
using EmployeeManagement.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
namespace EmployeeManagement.Web.Controllers;

[Authorize]
public class AttendanceController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AttendanceController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    // GET: /Attendance
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var records =
                await client.GetFromJsonAsync<List<AttendanceViewModel>>(
                    "api/attendance");

            var employees =
                await client.GetFromJsonAsync<List<EmployeeViewModel>>(
                    "api/employees");

            ViewBag.Employees = employees ?? new List<EmployeeViewModel>();

            return View(records ?? new List<AttendanceViewModel>());
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "Unable to connect to Employee API.";
            ViewBag.Employees = new List<EmployeeViewModel>();

            return View(new List<AttendanceViewModel>());
        }
    }

    // POST: /Attendance/CheckIn
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(int employeeId)
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var request = new
            {
                employeeId = employeeId
            };

            var response = await client.PostAsJsonAsync(
                "api/attendance/checkin",
                request);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Employee checked in successfully.";
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                TempData["Error"] = error;
            }
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Unable to connect to Employee API.";
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: /Attendance/CheckOut
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOut(int employeeId)
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var response = await client.PutAsync(
                $"api/attendance/checkout/{employeeId}",
                null);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Employee checked out successfully.";
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                TempData["Error"] = error;
            }
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Unable to connect to Employee API.";
        }

        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> MonthlySummary(
    int? employeeId,
    int? month,
    int? year)
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            var employees =
                await client.GetFromJsonAsync<List<EmployeeViewModel>>(
                    "api/employees");

            ViewBag.Employees = employees ?? new List<EmployeeViewModel>();

            if (!employeeId.HasValue)
            {
                return View();
            }

            var selectedMonth = month ?? DateTime.Today.Month;
            var selectedYear = year ?? DateTime.Today.Year;

            if (selectedMonth < 1 || selectedMonth > 12 ||
                selectedYear < 2000 || selectedYear > 2100)
            {
                ModelState.AddModelError("", "Invalid month or year.");
                return View();
            }

            var url =
                $"api/attendance/employee/{employeeId.Value}/monthly-summary" +
                $"?month={selectedMonth}&year={selectedYear}";

            var response = await client.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                ModelState.AddModelError("", "Employee not found.");
                return View();
            }

            response.EnsureSuccessStatusCode();

            var summary =
                await response.Content.ReadFromJsonAsync
                    <MonthlyAttendanceSummaryViewModel>();

            ViewBag.SelectedEmployeeId = employeeId.Value;
            ViewBag.SelectedMonth = selectedMonth;
            ViewBag.SelectedYear = selectedYear;

            return View(summary);
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "Unable to connect to Employee API.";
            return View();
        }
    }

}
