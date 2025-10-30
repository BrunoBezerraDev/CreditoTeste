using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Model;
using Xunit;
using Cliente.API.Controllers;

namespace ClienteAPI.Tests
{
    public class ClienteControllerTests
    {
        [Fact]
        public async Task Cadastrar_Cliente_PublicaMensagem()
        {
            var publishMock = new Mock<IPublishEndpoint>();
            var controller = new ClienteController(publishMock.Object);

            var cliente = new ClienteDTO { Nome = "Bruno", Cpf = "12345678900", Email = "teste@test.com", Renda = 5000, DataNascimento = new System.DateTime(1990, 1, 1) };
            var result = await controller.Cadastrar(cliente);

            publishMock.Verify(x => x.Publish(cliente, default), Times.Once);
            Assert.IsType<CreatedAtActionResult>(result);
        }
    }
}
