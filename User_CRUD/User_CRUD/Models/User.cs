using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata.Ecma335;

namespace User_CRUD.Models
{
    public class User : IdentityUser
    {
        public string? FirstName { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
        public string? LastName { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
        [ForeignKey("Adress")]
        public int? AdressId { get; set; }
        public Adress? Adress { get; set; }
        public DateOnly RegisterDate { get; set; }
        public bool Active { get; set; }
    }
}
