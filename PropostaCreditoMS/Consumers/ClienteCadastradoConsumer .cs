using MassTransit;
using Model;

namespace PropostaCreditoMS.Consumers;

public class ClienteCadastradoConsumer : IConsumer<ClienteDTO>
{
    public async Task Consume(ConsumeContext<ClienteDTO> context)
    {
        var cliente = context.Message;

        var score = cliente.ScoreCredito;
        var proposta = new PropostaDTO
        {
            ClienteId = cliente.Id,
            ScoreCredito = cliente.ScoreCredito
        };

        // Regras de score
        if (score <= 100)
        {
            proposta.Aprovada = false;
            proposta.LimiteCredito = 0;
            proposta.CartoesPermitidos = 0;
        }
        else if (score <= 500)
        {
            proposta.Aprovada = true;
            proposta.LimiteCredito = 1000;
            proposta.CartoesPermitidos = 1;
        }
        else
        {
            proposta.Aprovada = true;
            proposta.LimiteCredito = 5000;
            proposta.CartoesPermitidos = 2;
        }

        Console.WriteLine($"Proposta gerada para {cliente.Nome} | Score: {score} | Aprovada: {proposta.Aprovada}");

        if (proposta.Aprovada)
        {
            await context.Publish(proposta);
        }
    }
}
