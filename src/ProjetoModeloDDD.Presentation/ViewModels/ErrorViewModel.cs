namespace ProjetoModeloDDD.Presentation.ViewModels;

// ViewModel padrão para exibição de detalhes na página de erro
public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
