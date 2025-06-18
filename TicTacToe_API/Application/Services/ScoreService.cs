using Application.DTOs;
using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ScoreService :IScoreService
    {
        private readonly IScoreRepository _repository;

        public ScoreService(IScoreRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<PlayerScoreDTO>> GetScoresAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<PlayerScoreDTO> UpdateScoreAsync(string winner)
        {
            return await _repository.UpdateScoreAsync(winner);
        }

        public async Task<PlayerScoreDTO> UpdateDrawAsync()
        {
            return await _repository.UpdateDrawAsync();
        }

        public async Task ResetScoresAsync()
        {
            await _repository.ClearAllAsync();
        }
    }
}
