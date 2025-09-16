using Microsoft.Extensions.Hosting;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(services => {
        // Adicione aqui a injeção de dependências, se necessário.
    })
    .Build();

host.Run();