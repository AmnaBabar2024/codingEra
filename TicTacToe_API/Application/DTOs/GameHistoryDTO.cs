using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class GameHistoryDTO
    {
        public string Winner { get; set; }
        public DateTime PlayedAt { get; set; }
    }
}
