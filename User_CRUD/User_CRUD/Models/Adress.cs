namespace User_CRUD.Models
{
    public class Adress
    {
        public int Id { get; set; }
        public string? PublicPlace { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
        public int Number { get; set; }
        public string? Neighborhood { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
        public string? City { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
        public string? State { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
        public long ZipCode { get; set; }
        public string? Country { get; set; } //Não pode ser REQUIRED, para poder usar no UPDATE.
    }
}
