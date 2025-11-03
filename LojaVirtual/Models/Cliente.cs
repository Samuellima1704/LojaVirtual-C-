using System;

namespace LojaVirtual.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }

        // Relacionamento com Produto
        public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
    }
}