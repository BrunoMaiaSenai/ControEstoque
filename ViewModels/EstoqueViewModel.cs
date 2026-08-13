using ControleEstoque.Models;
using ControleEstoque.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ControleEstoque.ViewModels;

public class EstoqueViewModel : ViewModelBase
{
    private readonly EstoqueService _estoqueService;
    private string _codigo = string.Empty;
    private string _nome = string.Empty;
    private decimal _preco;
    private int _quantidade;
    private Produto? _produtoSelecionado;

    public EstoqueViewModel()
        : this(new EstoqueService())
    {
    }

    public EstoqueViewModel(
        EstoqueService estoqueService)
    {
        _estoqueService = estoqueService
            ?? throw new ArgumentNullException(
                nameof(estoqueService));

        Produtos = new ObservableCollection<Produto>();

        AdicionarCommand = new RelayCommand(
            AdicionarProduto,
            PodeAdicionarProduto);

        RemoverCommand = new RelayCommand(
            RemoverProduto,
            PodeRemoverProduto);

        LimparCommand = new RelayCommand(
            LimparFormulario);
    }

    public ObservableCollection<Produto> Produtos { get; }

    public string Codigo
    {
        get => _codigo;
        set
        {
            if (SetProperty(ref _codigo, value))
            {
                AtualizarComandos();
            }
        }
    }

    public string Nome
    {
        get => _nome;
        set
        {
            if (SetProperty(ref _nome, value))
            {
                AtualizarComandos();
            }
        }
    }

    public decimal Preco
    {
        get => _preco;
        set
        {
            if (SetProperty(ref _preco, value))
            {
                AtualizarComandos();
            }
        }
    }

    public int Quantidade
    {
        get => _quantidade;
        set
        {
            if (SetProperty(ref _quantidade, value))
            {
                AtualizarComandos();
            }
        }
    }

    public Produto? ProdutoSelecionado
    {
        get => _produtoSelecionado;
        set
        {
            if (SetProperty(
                ref _produtoSelecionado,
                value))
            {
                AtualizarComandos();
            }
        }
    }

    public ICommand AdicionarCommand { get; }
    public ICommand RemoverCommand { get; }
    public ICommand LimparCommand { get; }

    public bool PodeAdicionarProduto()
    {
        return !string.IsNullOrWhiteSpace(Codigo)
            && !string.IsNullOrWhiteSpace(Nome)
            && Preco > 0
            && Quantidade >= 0;
    }

    public bool PodeRemoverProduto()
    {
        return ProdutoSelecionado is not null;
    }

    private void AdicionarProduto()
    {
        var produto = new Produto
        {
            Id = ObterProximoId(),
            Codigo = Codigo.Trim(),
            Nome = Nome.Trim(),
            Preco = Preco,
            Quantidade = Quantidade,
            Ativo = true
        };

        _estoqueService.Adicionar(produto);
        Produtos.Add(produto);

        LimparFormulario();
    }

    private void RemoverProduto()
    {
        if (ProdutoSelecionado is null)
            return;

        _estoqueService.Remover(
            ProdutoSelecionado.Id);

        Produtos.Remove(
            ProdutoSelecionado);

        ProdutoSelecionado = null;
    }

    private void LimparFormulario()
    {
        Codigo = string.Empty;
        Nome = string.Empty;
        Preco = 0;
        Quantidade = 0;
        ProdutoSelecionado = null;
    }

    private int ObterProximoId()
    {
        if (Produtos.Count == 0)
            return 1;

        return Produtos.Max(
            produto => produto.Id) + 1;
    }

    private void AtualizarComandos()
    {
        if (AdicionarCommand is RelayCommand adicionar)
        {
            adicionar.RaiseCanExecuteChanged();
        }

        if (RemoverCommand is RelayCommand remover)
        {
            remover.RaiseCanExecuteChanged();
        }
    }
}