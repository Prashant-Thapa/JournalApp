using MauiApp1.Models;

namespace MauiApp1.Services;

/// <summary>
/// Interface for export operations.
/// </summary>
public interface IExportService
{
    /// <summary>
    /// Exports journal entries to PDF.
    /// </summary>
    Task<byte[]> ExportToPdfAsync(List<JournalEntry> entries);

    /// <summary>
    /// Exports entries within a date range to PDF.
    /// </summary>
    Task<byte[]> ExportDateRangeToPdfAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// Saves PDF to the device.
    /// </summary>
    Task<string> SavePdfToDeviceAsync(byte[] pdfData, string fileName);
}
