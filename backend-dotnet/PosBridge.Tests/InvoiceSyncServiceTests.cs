using PosBridge.Api.Application.Services;
using PosBridge.Api.Domain.Entities;
using Xunit;

namespace PosBridge.Tests;

public sealed class InvoiceSyncServiceTests
{
    [Fact]
    public void SyncOfflineInvoice_ComputesGrandTotalAndDueAmount()
    {
        var service = new InvoiceSyncService();
        var invoice = new PosInvoice(
            idempotencyKey: "idem-001",
            storeId: 1,
            invoiceNo: "INV-2026-1001",
            createdAtUtc: DateTimeOffset.UtcNow,
            lines: new[]
            {
                new PosInvoiceLine(ProductId: 10, Sku: "SKU-010", Quantity: 2m, UnitPrice: 250.50m),
                new PosInvoiceLine(ProductId: 11, Sku: "SKU-011", Quantity: 1m, UnitPrice: 99.00m),
            },
            paidAmount: 400.00m
        );

        var result = service.SyncOfflineInvoice(invoice);

        Assert.False(result.WasDuplicate);
        Assert.Equal(600.00m, result.GrandTotal);
        Assert.Equal(200.00m, result.DueAmount);
    }

    [Fact]
    public void SyncOfflineInvoice_DeduplicatesRetriedIdempotencyKey()
    {
        var service = new InvoiceSyncService();
        var invoice = new PosInvoice(
            idempotencyKey: "idem-dup-999",
            storeId: 1,
            invoiceNo: "INV-2026-1002",
            createdAtUtc: DateTimeOffset.UtcNow,
            lines: new[] { new PosInvoiceLine(ProductId: 1, Sku: "SKU-001", Quantity: 1m, UnitPrice: 100m) },
            paidAmount: 100m
        );

        var first = service.SyncOfflineInvoice(invoice);
        var second = service.SyncOfflineInvoice(invoice);

        Assert.False(first.WasDuplicate);
        Assert.True(second.WasDuplicate);
        Assert.Equal(first.InvoiceNo, second.InvoiceNo);
    }

    [Fact]
    public void PosInvoice_RejectsNegativePaidAmount()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PosInvoice(
                idempotencyKey: "idem-err",
                storeId: 1,
                invoiceNo: "INV-ERR",
                createdAtUtc: DateTimeOffset.UtcNow,
                lines: new[] { new PosInvoiceLine(ProductId: 1, Sku: "SKU-001", Quantity: 1m, UnitPrice: 50m) },
                paidAmount: -10m
            )
        );
    }
}