using Domain.Entities;

namespace Application.Interfaces
{
    public interface IPaymentRepository
    {
        Task<Payment> GetByBookingAsync(Guid bookingId);

        Task<Payment> GetByTransactionAsync(string transactionId);
    }
}