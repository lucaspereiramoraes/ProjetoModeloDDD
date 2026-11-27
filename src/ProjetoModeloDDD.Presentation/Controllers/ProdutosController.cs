using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjetoModeloDDD.Application.Interface;
using ProjetoModeloDDD.Domain.Entities;
using ProjetoModeloDDD.Presentation.ViewModels;

namespace ProjetoModeloDDD.Presentation.Controllers;

public class ProdutosController : Controller
{
    private readonly IProdutoAppService _produtoAppService;
    private readonly IClienteAppService _clienteAppService;
    private readonly IMapper _mapper;

    public ProdutosController(
        IProdutoAppService produtoAppService,
        IClienteAppService clienteAppService,
        IMapper mapper)
    {
        _produtoAppService = produtoAppService;
        _clienteAppService = clienteAppService;
        _mapper = mapper;
    }

    // GET: Produtos
    public IActionResult Index()
    {
        var produtoViewModel = _mapper.Map<IEnumerable<ProdutoViewModel>>(_produtoAppService.GetAll());
        return View(produtoViewModel);
    }

    // GET: Produtos/Details/5
    public IActionResult Details(int id)
    {
        var produto = _produtoAppService.GetById(id);
        if (produto == null) return NotFound();

        var produtoViewModel = _mapper.Map<ProdutoViewModel>(produto);
        return View(produtoViewModel);
    }

    // GET: Produtos/Create
    public IActionResult Create()
    {
        ViewBag.ClienteId = new SelectList(_clienteAppService.GetAll(), "ClienteId", "Nome");
        return View();
    }

    // POST: Produtos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ProdutoViewModel produtoViewModel)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ClienteId = new SelectList(_clienteAppService.GetAll(), "ClienteId", "Nome", produtoViewModel.ClienteId);
            return View(produtoViewModel);
        }

        var produtoDomain = _mapper.Map<Produto>(produtoViewModel);
        _produtoAppService.Add(produtoDomain);

        return RedirectToAction(nameof(Index));
    }

    // GET: Produtos/Edit/5
    public IActionResult Edit(int id)
    {
        var produto = _produtoAppService.GetById(id);
        if (produto == null) return NotFound();

        var produtoViewModel = _mapper.Map<ProdutoViewModel>(produto);
        ViewBag.ClienteId = new SelectList(_clienteAppService.GetAll(), "ClienteId", "Nome", produtoViewModel.ClienteId);
        return View(produtoViewModel);
    }

    // POST: Produtos/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(ProdutoViewModel produtoViewModel)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ClienteId = new SelectList(_clienteAppService.GetAll(), "ClienteId", "Nome", produtoViewModel.ClienteId);
            return View(produtoViewModel);
        }

        var produtoDomain = _mapper.Map<Produto>(produtoViewModel);
        _produtoAppService.Update(produtoDomain);

        return RedirectToAction(nameof(Index));
    }

    // GET: Produtos/Delete/5
    public IActionResult Delete(int id)
    {
        var produto = _produtoAppService.GetById(id);
        if (produto == null) return NotFound();

        var produtoViewModel = _mapper.Map<ProdutoViewModel>(produto);
        return View(produtoViewModel);
    }

    // POST: Produtos/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var produto = _produtoAppService.GetById(id);
        if (produto == null) return NotFound();

        _produtoAppService.Remove(produto);
        return RedirectToAction(nameof(Index));
    }
}
