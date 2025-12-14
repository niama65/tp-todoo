using tp_todoo.Models;
using tp_todoo.ViewModels;

namespace tp_todoo.Mappers
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(TodoAddVm vm)
        {



            return new Todo
            {
                Libelle = vm.Libelle,
                DateLimite = vm.DateLimite,
                Statut = vm.Statut,
                Description = vm.Description
            };


        }

    }
}
