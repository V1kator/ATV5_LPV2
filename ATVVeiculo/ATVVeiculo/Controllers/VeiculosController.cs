using Microsoft.AspNetCore.Mvc;
using ATVVeiculo.Models;
using System.Collections.Generic;
using System.Linq;

namespace ATVVeiculo.Controllers
{
    public class VeiculosController : Controller
    {
        // Simulando um banco de dados em memória
        public static List<VeiculoViewModel> Veiculos = new List<VeiculoViewModel>();

        // GET: Veiculos
        public IActionResult Index()
        {
            return View(Veiculos);
        }

        // GET: Veiculos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Veiculos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(VeiculoViewModel veiculo)
        {
            if (ModelState.IsValid)
            {
                Veiculos.Add(veiculo);
                TempData["Mensagem"] = "Veículo cadastrado com sucesso!";
                return RedirectToAction(nameof(Index));
            }

            return View(veiculo);
        }

        // GET: Veiculos/Edit/{placa}
        public IActionResult Edit(string placa)
        {
            var existente = Veiculos.FirstOrDefault(v => v.Placa == placa);
            if (existente == null)
                return NotFound();

            // Marca que é edição
            var veiculoVm = new VeiculoViewModel
            {
                IsEdit = true,
                Placa = existente.Placa,
                Renavam = existente.Renavam,
                Chassi = existente.Chassi,
                AnoFabricacao = existente.AnoFabricacao,
                AnoModelo = existente.AnoModelo,
                TipoCombustivel = existente.TipoCombustivel,
                ValorSeguro = existente.ValorSeguro,
                NomeProprietario = existente.NomeProprietario
            };

            return View(veiculoVm);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(VeiculoViewModel veiculo)
        {
            veiculo.IsEdit = true; // mantém a flag para ignorar placa

            if (!ModelState.IsValid)
                return View(veiculo);

            // Localiza o veículo original na lista
            var existente = Veiculos.FirstOrDefault(v => v.Placa == veiculo.Placa);
            if (existente == null)
                return NotFound();

            // Atualiza todos os campos
            existente.Renavam = veiculo.Renavam;
            existente.Chassi = veiculo.Chassi;
            existente.AnoFabricacao = veiculo.AnoFabricacao;
            existente.AnoModelo = veiculo.AnoModelo;
            existente.TipoCombustivel = veiculo.TipoCombustivel;
            existente.ValorSeguro = veiculo.ValorSeguro;
            existente.NomeProprietario = veiculo.NomeProprietario;

            TempData["Mensagem"] = "Veículo atualizado com sucesso!";
            return RedirectToAction(nameof(Index));
        }





        // GET: Veiculos/Delete/{placa}
        public IActionResult Delete(string placa)
        {
            var existente = Veiculos.FirstOrDefault(v => v.Placa == placa);
            if (existente == null)
                return NotFound();

            return View(existente);
        }

        // POST: Veiculos/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string placa)
        {
            var existente = Veiculos.FirstOrDefault(v => v.Placa == placa);
            if (existente == null)
                return NotFound();

            Veiculos.Remove(existente);
            TempData["Mensagem"] = "Veículo excluído com sucesso!";
            return RedirectToAction(nameof(Index));
        }
    }
}
