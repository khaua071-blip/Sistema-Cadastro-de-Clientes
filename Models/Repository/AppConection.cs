namespace CadastroClientes.Models.Repository
{
    public class AppConection
    {
        public string ConnectionString { get; set; }

        public AppConection (IConfiguration configuration)

        {
            ConnectionString = configuration.GetConnectionString("ConnString");
        }

        
    }
}
