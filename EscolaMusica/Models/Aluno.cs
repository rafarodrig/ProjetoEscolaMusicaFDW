using System.ComponentModel.DataAnnotations;

namespace EscolaMusica.Models
{
    public class Aluno 
    {
        public int Id { get; set; }
        public string UsuarioId { get; set; } = "";
        public Usuario? Usuario { get; set; }

        [Display(Name = "Data de cadastro")]
        public DateTime DataCadastro { get; set; } = DateTime.Now;
        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();

 
    }
}
