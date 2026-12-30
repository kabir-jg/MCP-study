using BusinessApi.Data;
using BusinessApi.Models;
using BusinessApi.Repositories.Interfaces;
using System.Linq;


namespace BusinessApi.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly ApplicationDbContext _dbContext;

    public PaymentRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public Payment Create (Payment payment)
    {
        _dbContext.Payments.Add(payment);
        _dbContext.SaveChanges();
        return payment;
    }

    public Payment? GetById(int id)
    {
        return _dbContext.Payments.FirstOrDefault(p => p.Id == id);
    }
    
}