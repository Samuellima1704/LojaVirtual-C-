namespace LojaVirtual.Models.ViewModels
{
    public class ProdutosPorClienteVM
    {
        public string? Cliente { get; set; }
        public List<string> Produtos { get; set; } = new();
    }
}
