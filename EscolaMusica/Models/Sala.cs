using System.ComponentModel.DataAnnotations;

namespace EscolaMusica.Models
{
    public class Sala
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da sala é obrigatório.")]
        [Display(Name = "Nome da sala")]
        [MaxLength(50, ErrorMessage = "O nome pode ter no máximo 50 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A capacidade é obrigatória.")]
        [Range(1, 100, ErrorMessage = "A capacidade deve ser entre 1 e 100 alunos.")]
        [Display(Name = "Capacidade (nº de alunos)")]
        public int Capacidade { get; set; }

        [Display(Name = "Localização")]
        [MaxLength(100)]
        public string? Localizacao { get; set; }

        [Display(Name = "Tipo da sala")]
        public TipoSala Tipo { get; set; }

        [Display(Name = "Observações")]
        [MaxLength(200)]
        public string? Observacoes { get; set; }

        // Uma sala pode ser usada por várias turmas
        public List<Turma> Turmas { get; set; } = new();
    }

    public enum TipoSala
    {
        [Display(Name = "Sala de Aula")]
        SalaAula = 1,

        [Display(Name = "Laboratório de Música")]
        Laboratorio = 2,

        [Display(Name = "Estúdio de Gravação")]
        Studio = 3,

        [Display(Name = "Auditório")]
        Auditorio = 4
    }
}