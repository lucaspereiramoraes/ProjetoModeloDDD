using System.ComponentModel.DataAnnotations;

namespace ProjetoModeloDDD.Presentation.ViewModels;

// Representação de dados de Produto para exibição e validação nas telas (Views)
public class ProdutoViewModel
{
    [Key]
    public int ProdutoId { get; set; }

    // Valida obrigatoriedade e limites de caracteres do nome
    [Required(ErrorMessage = "Preencha o campo Nome")]
    [MaxLength(100, ErrorMessage = "Máximo {0} caracteres")]
    [MinLength(2, ErrorMessage = "Mínimo {0} caracteres")]
    public string Nome { get; set; }

    // Formata como moeda e valida intervalo numérico
    [DataType(DataType.Currency)]
    [Range(typeof(decimal), "0", "9999999999999999")]
    [Required(ErrorMessage = "Preencha um Valor")]
    public decimal Valor { get; set; }

    // Personaliza o rótulo exibido no formulário
    [Display(Name = "Disponível?")]
    public bool Disponivel { get; set; }

    // Vínculo com o Cliente proprietário do produto
    public int ClienteId { get; set; }
    public virtual ClienteViewModel? Cliente { get; set; }
}