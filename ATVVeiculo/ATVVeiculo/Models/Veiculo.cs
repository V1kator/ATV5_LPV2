namespace ATVVeiculo.Models;

public class Veiculo
{
    public string placa { get; set; }
    public string renavam { get; set; }
    public string chassi { get; set; }
    public DateOnly anoFabricacao { get; set; }
    public DateOnly anoModelo { get; set; }
    public string tipoCombustivel { get; set; }
    public decimal valorSeguro { get; set; }
    public string nomeProprietario { get; set; }
}