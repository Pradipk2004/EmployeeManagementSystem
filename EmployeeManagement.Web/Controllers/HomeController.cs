
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using EmployeeManagement.Web.ViewModels;

namespace EmployeeManagement.Web.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public HomeController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index()
    {
        // Get the configured EmployeeAPI client
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        try
        {
            // Call Employee API
            var response = await client.GetAsync("api/employees");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = $"API returned status: {(int)response.StatusCode}";
                return View(new List<EmployeeViewModel>());
            }

            // Read JSON response
            var json = await response.Content.ReadAsStringAsync();

            // Convert JSON into employee objects
            var employees =
                JsonSerializer.Deserialize<List<EmployeeViewModel>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return View(employees ?? new List<EmployeeViewModel>());
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View(new List<EmployeeViewModel>());
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
