using Domain.Entities;

namespace Application.Interfaces
{
    public interface IRefundRepository
    {
        Task<IEnumerable<Refund>> GetByPaymentAsync(Guid paymentId);

        Task<IEnumerable<Refund>> GetPendingAsync();
    }
}