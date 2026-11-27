using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProjetoModeloDDD.Application.Interface;
using ProjetoModeloDDD.Domain.Entities;
using ProjetoModeloDDD.Presentation.ViewModels;

namespace ProjetoModeloDDD.Presentation.Controllers;

public class ClientesController : Controller
{
    private readonly IClienteAppService _clienteAppService;
    private readonly IMapper _mapper;

    public ClientesController(IClienteAppService clienteAppService, IMapper mapper)
    {
        _clienteAppService = clienteAppService;
        _mapper = mapper;
    }

    // GET: Clientes
    public IActionResult Index()
    {
        var clientes = _clienteAppService.GetAll();
        var clienteViewModel = _mapper.Map<IEnumerable<ClienteViewModel>>(clientes);
        return View(clienteViewModel);
    }

    // GET: Clientes/Especiais
    public IActionResult Especiais()
    {
        var clienteViewModel = _mapper.Map<IEnumerable<ClienteViewModel>>(_clienteAppService.ObterClientesEspeciais());
        return View(clienteViewModel);
    }

    // GET: Clientes/Details/5
    public IActionResult Details(int id)
    {
        var cliente = _clienteAppService.GetById(id);
        if (cliente == null) return NotFound();

        var clienteViewModel = _mapper.Map<ClienteViewModel>(cliente);
        return View(clienteViewModel);
    }

    // GET: Clientes/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Clientes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ClienteViewModel clienteViewModel)
    {
        if (!ModelState.IsValid) return View(clienteViewModel);

        var clienteDomain = _mapper.Map<Cliente>(clienteViewModel);
        _clienteAppService.Add(clienteDomain);

        return RedirectToAction(nameof(Index));
    }

    // GET: Clientes/Edit/5
    public IActionResult Edit(int id)
    {
        var cliente = _clienteAppService.GetById(id);
        if (cliente == null) return NotFound();

        var clienteViewModel = _mapper.Map<ClienteViewModel>(cliente);
        return View(clienteViewModel);
    }

    // POST: Clientes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(ClienteViewModel clienteViewModel)
    {
        if (!ModelState.IsValid) return View(clienteViewModel);

        var clienteDomain = _mapper.Map<Cliente>(clienteViewModel);
        _clienteAppService.Update(clienteDomain);

        return RedirectToAction(nameof(Index));
    }

    // GET: Clientes/Delete/5
    public IActionResult Delete(int id)
    {
        var cliente = _clienteAppService.GetById(id);
        if (cliente == null) return NotFound();

        var clienteViewModel = _mapper.Map<ClienteViewModel>(cliente);
        return View(clienteViewModel);
    }

    // POST: Clientes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var cliente = _clienteAppService.GetById(id);
        if (cliente == null) return NotFound();

        _clienteAppService.Remove(cliente);

        return RedirectToAction(nameof(Index));
    }
}