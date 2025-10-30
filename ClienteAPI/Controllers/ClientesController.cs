using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace Cliente.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClienteController : ControllerBase
{
    private readonly IPublishEndpoint _publishEndpoint;

    public ClienteController(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    // POST api/Cliente/Cadastrar
    [HttpPost("Cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] ClienteDTO cliente)
    {
        cliente.Id = Guid.NewGuid();

        // Salva em memória
        ClienteStorage.Clientes[cliente.Id] = cliente;

        // Publica a mensagem para os consumidores (PropostaCreditoMS) RabbitMQ
        await _publishEndpoint.Publish(cliente);

        return CreatedAtAction(nameof(ObterTodos), new { id = cliente.Id }, cliente);
    }

    // GET api/Cliente/BuscarTodos
    [HttpGet("BuscarTodos")]
    public IActionResult ObterTodos()
    {
        return Ok(ClienteStorage.Clientes.Values);
    }
}
