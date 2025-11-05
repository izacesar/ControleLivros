using System.ComponentModel.DataAnnotations;

namespace ControleLivros.Models;

public class Livro
{
    public int Id { get; set; }

    [StringLength(100, MinimumLength = 1, ErrorMessage = "O titulo deve ter entre 1 e 100 letras.")]
    [Required(ErrorMessage = "O Campo é obrigatório.")]
    public string Titulo { get; set; }
    public string Autor { get; set; }

    [Range(1450, 2100, ErrorMessage = "O ano de publicação deve estar entre 1450 e 2100.")]
    [Required(ErrorMessage = "O Campo é obrigatório.")]
    [Display(Name = "Data de Publicação")]
    public int AnoPublicacao { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo.")]
    [Required(ErrorMessage = "O Campo é obrigatório.")]
    public int Estoque { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "A categoruia não pode ser negativa.")]
    [Required(ErrorMessage = "O Campo é obrigatório.")]
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
}
