using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using SmartEnergyApp.Models;
using SmartEnergyApp.Services;
using System.Diagnostics;

namespace SmartEnergyApp.Controllers
{
    public class HomeController : Controller
    {
        private static MLService _mlService = new MLService();

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Upload(IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", file.FileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                _mlService.Train(path);

                TempData["Message"] = "✅ Model trained successfully!";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Predict(float temperature, float hour, float appliances)
        {
            try
            {
                var result = _mlService.Predict(temperature, hour, appliances);

                ViewBag.Result = result;

               
                if (result > 3)
                    ViewBag.Suggestion = "⚡ High usage! Reduce appliances.";
                else if (result > 2)
                    ViewBag.Suggestion = "⚠ Moderate usage. Optimize usage.";
                else
                    ViewBag.Suggestion = "✅ Energy usage is efficient!";

                return View("Result");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("Result");
            }
        }
    }


    }

