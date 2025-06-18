using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IGameHistoryRepository
    {
        Task SaveAsync(string winner);
        //Task AddHistoryAsync(GameHistoryDTO history);
        Task<IEnumerable<GameHistoryDTO>> GetAllAsync();
    }
}
