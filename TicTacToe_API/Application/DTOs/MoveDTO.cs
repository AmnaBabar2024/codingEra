using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class MoveDTO
    {
        public string Player { get; set; } // "X" or "O"
        public int Row { get; set; }
        public int Col { get; set; }
        public Guid GameId { get; set; }
    }
}
