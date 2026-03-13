using LicenseService.API.CORS.Commands;
using LicenseService.API.CORS.Handlers;
using LicenseService.API.CORS.Queries;
using LicenseService.API.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


[ApiController]
[Route("api/[controller]")]
public class LicenseController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ApplyLicenseHandler _applyHandler;
    private readonly GetLicensesHandler _queryHandler;
    public LicenseController(ApplicationDbContext context, ApplyLicenseHandler applyHandler,
      GetLicensesHandler queryHandler)
    {
        _context = context;
        _applyHandler = applyHandler;
        _queryHandler = queryHandler;
    }
  
    //[HttpGet]
    //public async Task<IActionResult> GetLicenses(Guid tenantId)
    //{
    //    var data = await _context.Licenses
    //        .Where(x => x.TenantId == tenantId)
    //        .ToListAsync();

    //    return Ok(data);
    //}

    //[HttpPost]
    //public async Task<IActionResult> ApplyLicense(License license)
    //{
    //    license.CreatedDate = DateTime.Now;

    //    _context.Licenses.Add(license);
    //    await _context.SaveChangesAsync();

    //    return Ok(license);
    //}


    [HttpPost("apply")]
    public async Task<IActionResult> ApplyLicense(ApplyLicenseCommand command)
    {
        var result = await _applyHandler.Handle(command);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetLicenses(Guid tenantId)
    {
        var query = new GetLicensesQuery { TenantId = tenantId };

        var result = await _queryHandler.Handle(query);

        return Ok(result);
    }
}