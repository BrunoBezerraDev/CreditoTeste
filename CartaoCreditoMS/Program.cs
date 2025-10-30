using MassTransit;
using CartaoCreditoMS.Consumers;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddMassTransit(x =>
        {
            x.AddConsumer<PropostaAprovadaConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host("rabbitmq", "/", h =>
                {
                    h.Username("guest");
                    h.Password("guest");
                });

                cfg.ReceiveEndpoint("cartao_credito_queue", e =>
                {
                    e.ConfigureConsumer<PropostaAprovadaConsumer>(context);
                });
            });
        });
    })
    .Build();

await host.RunAsync();
