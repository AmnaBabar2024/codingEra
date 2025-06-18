using Application.DTOs;
using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class GameHistoryService :IGameHistoryService
    {
        private readonly IGameHistoryRepository _repository;

        public GameHistoryService(IGameHistoryRepository repository)
        {
            _repository = repository;
        }
        public async Task SaveGameHistoryAsync(string winner)
        {
            await _repository.SaveAsync(winner);
        }
        public async Task<IEnumerable<GameHistoryDTO>> GetHistoryAsync()
        {
            return await _repository.GetAllAsync();
        }

    }
}
