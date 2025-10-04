using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IScoreService
    {
        Task<IEnumerable<PlayerScoreDTO>> GetScoresAsync();
        Task<PlayerScoreDTO> UpdateScoreAsync(string winner);
        Task<PlayerScoreDTO> UpdateDrawAsync();
        Task ResetScoresAsync();
    }
}
