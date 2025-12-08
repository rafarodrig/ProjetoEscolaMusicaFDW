using System.ComponentModel.DataAnnotations;

namespace EscolaMusica.Models
{
    public class Professor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A especialidade é obrigatória.")]
        [Display(Name = "Instrumento principal / especialidade")]
        [MaxLength(60, ErrorMessage = "A especialidade pode ter no máximo 60 caracteres.")]
        public string Especialidade { get; set; } = "Não definido";

        [Display(Name = "Data de contratação")]
        [DataType(DataType.Date)]
        public DateTime DataContratacao { get; set; } = DateTime.Now;

        [Display(Name = "Status")]
        public StatusProfessor Status { get; set; } = StatusProfessor.Ativo;

        public string UsuarioId { get; set; } = string.Empty;
        public Usuario? Usuario { get; set; }

        // Relacionamento: 1 → N
        public List<Turma> Turmas { get; set; } = new();
    }

    public enum StatusProfessor
    {
        Ativo = 1,
        Inativo = 2,
        Afastado = 3
    }
}