using BusinessApi.DTOs.Clubs;

namespace BusinessApi.Services.Interfaces;

public interface IClubService
{
    ClubResponse Create(ClubRequest clubRequest);
    
    ClubResponse? GetById(int id);
    ClubResponse? GetByName(string name);
    
}