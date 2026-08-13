using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ControleEstoque.Models;

namespace ControleEstoque.Services;

public class EstoqueService
{
    private readonly List<Produto> _produtos = new();

    public IReadOnlyList<Produto> BuscarTodos()
    {
        return _produtos.AsReadOnly();
    }

    public Produto? BuscarPorId(int id)
    {
        return _produtos.FirstOrDefault(
            produto => produto.Id == id);
    }

    public void Adicionar(Produto produto)
    {
        if (produto is null)
            throw new ArgumentNullException(nameof(produto));

        if (string.IsNullOrWhiteSpace(produto.Nome))
            throw new ArgumentException(
                "O nome do produto é obrigatório.",
                nameof(produto));

        if (string.IsNullOrWhiteSpace(produto.Codigo))
            throw new ArgumentException(
                "O código do produto é obrigatório.",
                nameof(produto));

        if (produto.Preco <= 0)
            throw new ArgumentException(
                "O preço deve ser maior que zero.",
                nameof(produto));

        if (produto.Quantidade < 0)
            throw new ArgumentException(
                "A quantidade não pode ser negativa.",
                nameof(produto));

        if (_produtos.Any(
            p => p.Codigo.Equals(
                produto.Codigo,
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                "Já existe um produto com este código.");
        }

        _produtos.Add(produto);
    }

    public void Remover(int id)
    {
        var produto = BuscarPorId(id);

        if (produto is null)
        {
            throw new InvalidOperationException(
                "Produto não encontrado.");
        }

        _produtos.Remove(produto);
    }

    public void Atualizar(Produto produto)
    {
        if (produto is null)
            throw new ArgumentNullException(nameof(produto));

        var existente = BuscarPorId(produto.Id);

        if (existente is null)
        {
            throw new InvalidOperationException(
                "Produto não encontrado.");
        }

        existente.Codigo = produto.Codigo;
        existente.Nome = produto.Nome;
        existente.Preco = produto.Preco;
        existente.Quantidade = produto.Quantidade;
        existente.Ativo = produto.Ativo;
    }
}