using System.ComponentModel.DataAnnotations;

namespace ControleLivros.Models;

public class Categoria
{
    public int Id { get; set; }

    [StringLength(100, MinimumLength = 1, ErrorMessage = "O nome deve ter entre 1 e 100 letras.")]
    [Required(ErrorMessage = "O Campo é obrigatório.")]
    public string Nome { get; set; }
}
