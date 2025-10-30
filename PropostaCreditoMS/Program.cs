using MassTransit;
using PropostaCreditoMS.Consumers;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddMassTransit(x =>
        {
            x.AddConsumer<ClienteCadastradoConsumer>();
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host("rabbitmq", "/", h =>
                {
                    h.Username("guest");
                    h.Password("guest");
                });

                cfg.ReceiveEndpoint("proposta_queue", e =>
                {
                    e.ConfigureConsumer<ClienteCadastradoConsumer>(context);
                });
            });
        });
    })
    .Build();

await host.RunAsync();
