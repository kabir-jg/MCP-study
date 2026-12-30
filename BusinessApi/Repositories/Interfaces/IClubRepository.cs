using BusinessApi.Models;

namespace BusinessApi.Repositories.Interfaces;

public interface IClubRepository
{
    Club Create(Club club);
    
    Club? GetById(int id);
    
    Club? GetByName(string name);
}