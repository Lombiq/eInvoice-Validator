using Lombiq.EInvoiceValidator.Models;

namespace Lombiq.EInvoiceValidator.Benchmark.Models;

public class BenchmarkRunResult
{
    public required InvoiceValidationResult Result { get; set; }
    public required long ElapsedMilliseconds { get; set; }
}
