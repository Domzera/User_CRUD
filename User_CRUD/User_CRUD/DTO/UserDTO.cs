using User_CRUD.Models;

namespace User_CRUD.DTO
{
    public class UserDTO
    {
        public string? Username { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
        public string? FirstName { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
        public string? LastName { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
        public Adress? Adress { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
        public DateOnly RegisterDate { get; set; }
        public bool Active { get; set; }
        public string? Email { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
        public string? Password { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
        public string? Phonenumber { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
    }
}
