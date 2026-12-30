using BusinessApi.Data;
using BusinessApi.Models;
using BusinessApi.Repositories.Interfaces;

namespace BusinessApi.Repositories;

public class ClubRepository : IClubRepository
{
    private readonly ApplicationDbContext _dbContext;
    
    public ClubRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public Club Create(Club club)
    {
        _dbContext.Clubs.Add(club);
        _dbContext.SaveChanges();
        return club;
    }
    
    public Club? GetById(int id)
    {
        return _dbContext.Clubs.FirstOrDefault(c => c.Id == id);
    }
    
    public Club? GetByName(string name)
    {
        return _dbContext.Clubs.FirstOrDefault(c => c.Name == name);
    }
}