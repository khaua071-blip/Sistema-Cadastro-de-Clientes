using CadastroClientes.Models;
using CadastroClientes.Models.Repositore;
using CadastroClientes.Models.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace CadastroClientes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        //Cie uma instância de ÎConfiguration para ler o arquivo de configuração appsettings.json
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json") 
            .Build();


        [HttpPost("Salvar")]
        public object Salvar([FromBody] Clientes cadastro)
        {
            try
            {
                var appConfig= new AppConection (configuration);

                

                ClientesRepository clientes = new ClientesRepository(appConfig);

                var retorno = clientes.GetCliente (cadastro.IdCliente);

                if (retorno != null)
                {
                    clientes.Atualizar(cadastro);
                }
                else 

                    clientes.Salvar(cadastro);
            }
            catch (Exception ex)
            {

            }
            return null;

        }

        [HttpPost("Alterar")]
        public object Alterar([FromBody] Clientes cadastro)
        {
            try
            {
                var appConfig = new AppConection(configuration);


                ClientesRepository clientes = new ClientesRepository(appConfig);
                clientes.Atualizar(cadastro);
            }
            catch (Exception ex)
            {

            }
            return null;

        }

        [HttpGet("Listar")]
        public object Listar()
        {
            List<Clientes> ListaCli = null;
            try
            {
                var appConfig = new AppConection(configuration);
                ClientesRepository clientesRepo = new ClientesRepository(appConfig);
                ListaCli = clientesRepo.Listar();
            }
            catch (Exception ex)
            {

            }
            return ListaCli;

            }

            [HttpDelete("Deletar")]
            public object Deletar(int IdCliente)
            {
                try
                {
                var appConfig = new AppConection(configuration);
                         ClientesRepository clientes = new ClientesRepository(appConfig);
                         bool retornoDelete = clientes.Deletar(IdCliente);

                return retornoDelete;

                }
                catch (Exception ex)
                {

                }
                return null;

            }

        [HttpGet("GetCliente")]
        public object GetCliente(int IdCliente)
        {
            try
            {
                var appConfig = new AppConection(configuration);    

                ClientesRepository cliente = new ClientesRepository(appConfig);
                var retorno = cliente.GetCliente(IdCliente);
                return retorno;

            }
            catch (Exception ex)
            {

            }
            return null;

        }

    }
 }
