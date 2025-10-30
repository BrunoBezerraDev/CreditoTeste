using MassTransit;
using MassTransit.Testing;
using CartaoCreditoMS.Consumers;
using Xunit;
using Model;

namespace CartaoCreditoMS.Tests
{
    public class PropostaGeradaConsumerTests
    {
        [Fact]
        public async Task Consumir_PropostaGerada_LogicaDeCartao()
        {
            var harness = new InMemoryTestHarness();
            var consumerHarness = harness.Consumer<PropostaAprovadaConsumer>();
            await harness.Start();
            try
            {
                var proposta = new PropostaDTO { ClienteId = System.Guid.NewGuid(), ScoreCredito = 600 };
                await harness.InputQueueSendEndpoint.Send(proposta);

                Assert.True(await consumerHarness.Consumed.Any<PropostaDTO>());
            }
            finally { await harness.Stop(); }
        }
    }
}
