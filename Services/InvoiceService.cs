using CrmApp.Data;
using CrmApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CrmApp.Services;

public class InvoiceService
{
    private readonly AppDbContext _db;
    public InvoiceService(AppDbContext db) { _db = db; }

    public string GenerateInvoiceNumber(int orgId)
    {
        var count = _db.Invoices.Count(i => i.OrganisationId == orgId);
        return $"INV-{orgId:D3}-{(count + 1):D4}";
    }

    public async Task MarkAsPaidAsync(int invoiceId, int orgId)
    {
        var invoice = await _db.Invoices
            .FirstOrDefaultAsync(i => i.Id == invoiceId && i.OrganisationId == orgId);
        if (invoice == null || invoice.Status == "Paid") return;

        invoice.Status = "Paid";

        var tx = new Transaction
        {
            Description = $"Invoice {invoice.InvoiceNumber} paid",
            Amount = invoice.Total,
            Type = "Earn",
            Category = "Invoice",
            InvoiceId = invoice.Id,
            OrganisationId = orgId,
            AddedByUserId = "",
            Date = DateTime.UtcNow
        };
        _db.Transactions.Add(tx);
        await _db.SaveChangesAsync();
    }
}
