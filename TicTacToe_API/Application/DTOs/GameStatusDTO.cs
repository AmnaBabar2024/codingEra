using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class GameStatusDTO
    {
        public List<List<string?>> Board { get; set; } = new();
        public string CurrentTurn { get; set; } = "X";
        public string? Winner { get; set; }
        public bool IsDraw { get; set; } = false;
        public bool GameOver => Winner != null || IsDraw;
    }
}
