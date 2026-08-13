using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ControleEstoque.Models;
/// <summary>
/// Classe produto
/// </summary>
public class Produto
{
    public int Id { get; set; }

    public string Codigo { get; set; } = string.Empty;

    public string Nome { get; set; } = string.Empty;

    public decimal Preco { get; set; }

    public int Quantidade { get; set; }

    public bool Ativo { get; set; } = true;
}
