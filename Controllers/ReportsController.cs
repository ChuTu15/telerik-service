// Controllers/ReportsController.cs
using Microsoft.AspNetCore.Mvc;
using Telerik.Reporting.Services;
using Telerik.Reporting.Services.AspNetCore;

[Route("api/[controller]")]
public class ReportsController : ReportsControllerBase
{
    public ReportsController(IReportServiceConfiguration cfg)
        : base(cfg) { }
}