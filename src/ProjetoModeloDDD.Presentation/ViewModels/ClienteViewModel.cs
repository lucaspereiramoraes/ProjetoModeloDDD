using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjetoModeloDDD.Presentation.ViewModels;

// Representação de dados de Cliente para exibição e validação nas telas (Views)
public class ClienteViewModel
{
    [Key]
    public int ClienteId { get; set; }

    // Validações de obrigatoriedade e tamanho do nome e sobrenome
    [Required(ErrorMessage = "Preencha o campo Nome")]
    [MaxLength(150, ErrorMessage = "Máximo {0} caracteres")]
    [MinLength(2, ErrorMessage = "Mínimo {0} caracteres")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "Preencha o campo Sobrenome")]
    [MaxLength(150, ErrorMessage = "Máximo {0} caracteres")]
    [MinLength(2, ErrorMessage = "Mínimo {0} caracteres")]
    public string Sobrenome { get; set; }

    // Valida formato de e-mail e personaliza o título do campo na tela
    [Required(ErrorMessage = "Preencha o campo Email")]
    [MaxLength(100, ErrorMessage = "Máximo {0} caracteres")]
    [EmailAddress(ErrorMessage = "Preencha um email válido")]
    [Display(Name = "E-mail")]
    public string Email { get; set; }

    // Oculta o campo na geração automática de formulários (preenchido pelo sistema)
    [ScaffoldColumn(false)]
    public DateTime DataCadastro { get; set; }

    public bool Ativo { get; set; }

    // Lista de produtos vinculados ao cliente
    public virtual IEnumerable<ProdutoViewModel>? Produtos { get; set; }
}