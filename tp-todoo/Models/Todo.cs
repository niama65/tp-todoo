using System.ComponentModel.DataAnnotations;
using tp_todoo.Enums;

namespace tp_todoo.Models
{
    public class Todo
    {
        public string Libelle { get; set; }
        public string Description { get; set; }

        public DateTime DateLimite { get; set; }

        public State Statut { get; set; }
    }
}
