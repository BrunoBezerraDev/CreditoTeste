using MassTransit;
using MassTransit.Testing;
using PropostaCreditoMS.Consumers;
using Model;
using Xunit;

namespace PropostaCreditoMS.Tests
{
    public class ClienteCadastradoConsumerTests
    {
        [Fact]
        public async Task Consumir_Cliente_PublicaPropostaGerada()
        {
            var harness = new InMemoryTestHarness();
            var consumerHarness = harness.Consumer<ClienteCadastradoConsumer>();
            await harness.Start();
            try
            {
                var cliente = new ClienteDTO { Id = System.Guid.NewGuid(), Nome = "Bruno", Cpf = "12345678900" };
                await harness.InputQueueSendEndpoint.Send(cliente);

                Assert.True(await consumerHarness.Consumed.Any<ClienteDTO>());
                Assert.True(await harness.Published.Any<PropostaDTO>());
            }
            finally { await harness.Stop(); }
        }
    }
}
