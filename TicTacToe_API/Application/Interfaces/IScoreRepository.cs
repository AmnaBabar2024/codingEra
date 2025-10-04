using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IScoreRepository
    {
        Task<IEnumerable<PlayerScoreDTO>> GetAllAsync();
        Task<PlayerScoreDTO> UpdateScoreAsync(string winner);
        Task<PlayerScoreDTO> UpdateDrawAsync();
        Task ClearAllAsync();
    }
}
