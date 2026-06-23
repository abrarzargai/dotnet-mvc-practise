using Microsoft.AspNetCore.Mvc;

public class ErrorController : Controller
{

    [Route("Error/404")]
    public IActionResult NotFound404()
    {
        return View();
    }

    [Route("Error/403")]
    public IActionResult Forbidden403()
    {
        return View();
    }

    [Route("Error/500")]
    public IActionResult ServerError500()
    {
        return View();
    }
}