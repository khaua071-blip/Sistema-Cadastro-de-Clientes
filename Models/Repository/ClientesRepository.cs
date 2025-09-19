using CadastroClientes.Models.Repository;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System.Data;
using System.Net;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json.Serialization;

namespace CadastroClientes.Models.Repository
{

    public class ClientesRepository
    {
        private AppConection _appConfig;
        

        public ClientesRepository(AppConection appConfig)
        {
            _appConfig = appConfig;
        }
        //Estrutura de conexão com o banco de dados, percebe que tem a PROC_INSERIR_CLIENTES que é a procedure que criei no banco de dados
        public void Salvar(Clientes clientes)
        {
            try
            {
                ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => false;
                
                using (SqlConnection connection = new SqlConnection(_appConfig.ConnectionString))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand("proc_Inserir_Clientes", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@IdCliente", clientes.IdCliente);
                        cmd.Parameters.AddWithValue("@Documento", clientes.Documento);
                        cmd.Parameters.AddWithValue("@Nome", clientes.Nome);
                        cmd.Parameters.AddWithValue("@Email", clientes.Email);
                        cmd.Parameters.AddWithValue("@Telefone", clientes.Telefone);
                        cmd.Parameters.AddWithValue("@Sexo", clientes.Sexo);
                        cmd.Parameters.AddWithValue("@UF", clientes.UF);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {

            }
            
           
        }

        //Estrutura de conexão com o banco de dados
        public void Atualizar(Clientes clientes)
        {

            try
            {
                using (SqlConnection connection = new SqlConnection(_appConfig.ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("PROC_UPTADE_CLIENTES", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@IdCliente", clientes.IdCliente);
                        cmd.Parameters.AddWithValue("@Documento", clientes.Documento);
                        cmd.Parameters.AddWithValue("@Nome", clientes.Nome);
                        cmd.Parameters.AddWithValue("@Email", clientes.Email);
                        cmd.Parameters.AddWithValue("@Telefone", clientes.Telefone);
                        cmd.Parameters.AddWithValue("@Sexo", clientes.Sexo);
                        cmd.Parameters.AddWithValue("@UF", clientes.UF);

                        cmd.ExecuteNonQuery();

                    }
                }
            }
            catch (Exception ex)
            {

            }
            //cabo   


        }
        //Estrutura do metodo listar    
        public List<Clientes> Listar()
        {
            List<Clientes> retorno = new List<Clientes>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_appConfig.ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("PROC_LISTAR_CLIENTES", connection))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {   //Lendo os dados do banco de dados, linha por linha
                            while (reader.Read())
                            {
                                Clientes cliente = new Clientes();

                                cliente.IdCliente = Convert.ToInt32(reader["IdCliente"].ToString());
                                cliente.UF = reader["UF"].ToString();
                                cliente.Email = reader["Email"].ToString();
                                cliente.Documento = reader["Documento"].ToString();
                                cliente.Nome = reader["Nome"].ToString();
                                cliente.Telefone = reader["Telefone"].ToString();
                                cliente.Sexo = reader["Sexo"].ToString();
                                //retornando a lista de clientes
                                retorno.Add(cliente);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return retorno;
        }






        public bool Deletar(int IdCliente)
        {
            bool retorno = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(_appConfig.ConnectionString))
                {
                    connection.Open();

                    //executando a procedure de deletar
                    using (SqlCommand cmd = new SqlCommand("PROC_DELETE_CLIENTES", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@IdCliente", IdCliente);

                        int Linhas = cmd.ExecuteNonQuery();

                        //IF=Se Linhas for maior que 0, ou seja, se tiver deletado alguma linha, o retorno será true
                        if (Linhas > 0)

                            retorno = true;


                    }
                }
            }
            catch (Exception ex)
            {

            }
            return retorno;


        }
        public Clientes? GetCliente(int IdCliente)
        {
            Clientes cliente= null;
            try
            {
                using (SqlConnection connection = new SqlConnection(_appConfig.ConnectionString))
                {
                    connection.Open();
                    //chamando a procedure que busca o cliente pelo IDcliente
                    using (SqlCommand cmd = new SqlCommand("PROC_GETt_CLIENTE", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdCliente", IdCliente);
                        //executando a procedure
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {  //se tiver linha, vai ler os dados
                            if (reader.Read())
                            {
                                cliente = new Clientes();

                                cliente.IdCliente = Convert.ToInt32(reader["IdCliente"].ToString());
                                cliente.UF = reader["UF"].ToString();
                                cliente.Email = reader["Email"].ToString();
                                cliente.Documento = reader["Documento"].ToString();
                                cliente.Nome = reader["Nome"].ToString();
                                cliente.Telefone = reader["Telefone"].ToString();
                                cliente.Sexo = reader["Sexo"].ToString();
                                return cliente;
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {

            }
            return cliente;




        }
    }
}

 
