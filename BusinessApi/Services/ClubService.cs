using BusinessApi.DTOs.Clubs;
using BusinessApi.Models;
using BusinessApi.Repositories.Interfaces;

namespace BusinessApi.Services.Interfaces;

public class ClubService: IClubService
{
    private readonly IClubRepository _clubRepository;
    
    public ClubService(IClubRepository clubRepository)
    {
        _clubRepository = clubRepository;
    }

    public ClubResponse Create(ClubRequest request)
    {
        var club = new Club
        {
            Name = request.Name,
            Email = request.Email,
            Address = request.Address
        };
        
        var createdClub = _clubRepository.Create(club);
        
        return new ClubResponse
        {
            Id = createdClub.Id,
            Name = createdClub.Name,
            Email = createdClub.Email,
            Address = createdClub.Address
        };
    }
    
    public ClubResponse? GetById(int id)
    {
        var club = _clubRepository.GetById(id);
        if (club is null)
        {
            return null;
        }

        return new ClubResponse
        {
            Id = club.Id,
            Name = club.Name,
            Email = club.Email,
            Address = club.Address
        };
    }

    public ClubResponse? GetByName(string name)
    {
       var club = _clubRepository.GetByName(name);
        if (club is null)
        {
            return null;
        }

        return new ClubResponse
        {
            Id = club.Id,
            Name = club.Name,
            Email = club.Email,
            Address = club.Address
        };
    }
}