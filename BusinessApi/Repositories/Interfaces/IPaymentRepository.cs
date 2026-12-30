using BusinessApi.Models;

namespace BusinessApi.Repositories.Interfaces;

public interface IPaymentRepository
{
    Payment Create(Payment payment);
    
    Payment? GetById(int id);
    

}