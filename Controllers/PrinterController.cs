using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Takeaway.Api.Services;

namespace Takeaway.Api.Controllers;

[ApiController]
//[Authorize(Roles = "admin")]
[AllowAnonymous]
[Route("api/printer")]
public class PrinterController(PrintService printer) : ControllerBase
{
    [HttpPost("test")]
    public async Task<IActionResult> Test()
    {
        await printer.TestAsync();
        return Ok(new { message = "Test print sent (check printer)." });
    }
    [HttpPost("open-drawer")]
    [Authorize] // Any logged-in staff can open the drawer
    public async Task<IActionResult> OpenDrawer()
    {
        // We send a blank receipt with just the drawer command
        var builder = new EscPosBuilder(58); // 58mm
        builder.OpenDrawer();

        await printer.PrintBytesAsync(builder.Build());
        return Ok(new { message = "Drawer signal sent" });

    }

}
