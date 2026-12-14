namespace Takeaway.Api.Dtos;

public record ReportRequest(
    DateTime? StartDate,
    DateTime? EndDate,
    Guid? StaffId);

public record ChartDataPoint(
    string Date,
    decimal TotalSales,
    int OrderCount);

public record StaffSalesData(
    string StaffName,
    decimal TotalSales,
    int OrderCount);

public record ReportResponse(
    decimal TotalSales,
    int TotalOrders,
    decimal AverageOrderValue,
    List<ChartDataPoint> ChartData,
    List<StaffSalesData> StaffBreakdown);