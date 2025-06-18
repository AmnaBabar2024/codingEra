using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class GameHistory
    {
        public int Id { get; set; }
        public string Winner { get; set; } = "";
        public DateTime PlayedAt { get; set; }
    }
}
