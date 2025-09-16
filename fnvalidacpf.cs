using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace challange_cpf
{
    public static class FnValidaCpf
    {
        [Function("fnvalidacpf")]
        public static async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = null)] HttpRequestData req,
            FunctionContext executionContext)
        {
            var log = executionContext.GetLogger("fnvalidacpf");
            log.LogInformation("Iniciando a validação do CPF.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            dynamic data = JsonConvert.DeserializeObject(requestBody);

            string cpf = data?.cpf;

            if (string.IsNullOrWhiteSpace(cpf))
            {
                var badReqResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badReqResponse.WriteStringAsync("Por favor, forneça um CPF no corpo da requisição.");
                return badReqResponse;
            }

            if (ValidarCPF(cpf))
            {
                log.LogInformation($"CPF Válido: {cpf}");
                var okResponse = req.CreateResponse(HttpStatusCode.OK);
                await okResponse.WriteAsJsonAsync(new { cpf, status = "Válido" });
                return okResponse;
            }
            else
            {
                log.LogWarning($"CPF Inválido: {cpf}");
                var badReqResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badReqResponse.WriteAsJsonAsync(new { cpf, status = "Inválido" });
                return badReqResponse;
            }
        }
        
        public static bool ValidarCPF(string cpf)
        {
            // Remove caracteres não numéricos
            cpf = new string(cpf.Where(char.IsDigit).ToArray());

            // Verifica se o CPF tem 11 dígitos
            if (cpf.Length != 11)
                return false;

            // Verifica se todos os dígitos são iguais (ex: 00000000000, 11111111111)
            if (cpf.All(c => c == cpf[0]))
                return false;

            // Calcula o primeiro dígito verificador
            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += int.Parse(cpf[i].ToString()) * (10 - i);

            int resto = soma % 11;
            int digitoVerificador1 = resto < 2 ? 0 : 11 - resto;

            if (int.Parse(cpf[9].ToString()) != digitoVerificador1)
                return false;

            // Calcula o segundo dígito verificador
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += int.Parse(cpf[i].ToString()) * (11 - i);

            resto = soma % 11;
            int digitoVerificador2 = resto < 2 ? 0 : 11 - resto;

            if (int.Parse(cpf[10].ToString()) != digitoVerificador2)
                return false;

            return true;
        }
    }
}
