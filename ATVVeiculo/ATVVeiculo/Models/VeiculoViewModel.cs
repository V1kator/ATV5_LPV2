using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ATVVeiculo.Validations;

namespace ATVVeiculo.Models
{
    public class VeiculoViewModel
    {
        public bool IsEdit { get; set; } = false; // true se estiver editando

        [Required(ErrorMessage = "A placa é obrigatória")]
        [RegularExpression(@"^[A-Z]{3}[0-9][A-Z][0-9]{2}$", ErrorMessage = "Placa inválida")]
        [PlacaUnica(ErrorMessage = "A placa já está cadastrada")]
        public string Placa { get; set; }

        [Required(ErrorMessage = "O Renavam é obrigatório.")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "O Renavam deve conter exatamente 11 dígitos.")]
        [RenavamValido(ErrorMessage = "O Renavam informado é inválido.")]
        public string Renavam { get; set; }

        [Required(ErrorMessage = "O Chassi é obrigatório.")]
        [ChassiValido(ErrorMessage = "O Chassi deve ter 17 caracteres alfanuméricos válidos (sem I, O ou Q).")]
        public string Chassi { get; set; }

        [Required(ErrorMessage = "O Ano de Fabricação é obrigatório.")]
        [Range(1980, 2100, ErrorMessage = "O Ano de Fabricação deve estar entre 1980 e o ano atual.")]
        public int AnoFabricacao { get; set; }

        [Required(ErrorMessage = "O Ano do Modelo é obrigatório.")]
        [Range(1980, 2100, ErrorMessage = "O Ano do Modelo deve estar entre 1980 e o ano atual + 1.")]
        public int AnoModelo { get; set; }

        [Required(ErrorMessage = "O tipo de combustível é obrigatório.")]
        [EnumDataType(typeof(TipoCombustivel), ErrorMessage = "Selecione um tipo de combustível válido.")]
        public TipoCombustivel TipoCombustivel { get; set; }

        [RequiredIf("AnoModelo", 2010, ErrorMessage = "O valor do seguro é obrigatório para veículos a partir de 2011.")]
        [Range(500, double.MaxValue, ErrorMessage = "O valor do seguro deve ser no mínimo 500.")]
        public decimal? ValorSeguro { get; set; }

        [Required(ErrorMessage = "O Nome do Proprietário é obrigatório.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "O nome deve ter entre 6 e 100 caracteres.")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s]+$", ErrorMessage = "O nome deve conter apenas letras e espaços.")]
        public string NomeProprietario { get; set; }
    }

    public enum TipoCombustivel
    {
        Gasolina,
        Diesel,
        Etanol,
        Flex,
        Elétrico,
        GNV
    }
}
