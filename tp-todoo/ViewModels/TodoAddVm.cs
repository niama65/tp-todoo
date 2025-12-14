using tp_todoo.Enums;
using System.ComponentModel.DataAnnotations;

namespace tp_todoo.ViewModels
{

    public class TodoAddVm
    {
        [Required(ErrorMessage = "Le libelle est obligatoire")]
        public string Libelle { get; set; }
        [Required]
        public string Description { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }
        [Required]
        public State Statut { get; set; }
    }
}
