using MassTransit;
using Model;

namespace CartaoCreditoMS.Consumers
{
    public class PropostaAprovadaConsumer : IConsumer<PropostaDTO>
    {
        public async Task Consume(ConsumeContext<PropostaDTO> context)
        {
            var proposta = context.Message;

            Console.WriteLine($"Recebida proposta: ClienteId={proposta.ClienteId}, " +
                              $"Aprovada={proposta.Aprovada}, Score={proposta.ScoreCredito}");

            // Só gera cartão se aprovado
            if (!proposta.Aprovada)
            {
                Console.WriteLine($"Proposta não aprovada. Nenhum cartão será emitido.");
                return;
            }

            // Gera cartões permitidos
            for (int i = 1; i <= proposta.CartoesPermitidos; i++)
            {
                var numeroCartao = GerarNumeroCartao();
                Console.WriteLine($"Cartão {i} criado: {numeroCartao} | " +
                                  $"Limite: R$ {proposta.LimiteCredito}");
            }

            await Task.CompletedTask;
        }

        private string GerarNumeroCartao()
        {
            var random = new Random();
            return string.Concat(Enumerable.Range(0, 4)
                .Select(_ => random.Next(1000, 9999).ToString()))
                .Insert(4, " ")
                .Insert(9, " ")
                .Insert(14, " ");
        }
    }
}
