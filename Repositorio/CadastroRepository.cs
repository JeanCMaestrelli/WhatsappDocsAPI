using Dapper;
using WhatsappDocsAPI.Models;
using Microsoft.AspNetCore.Mvc.Formatters;
using Npgsql;
using System.Data;
using WhatsappDocsAPI.Bkp;

namespace WhatsappDocsAPI.Repository
{
    public class CadastroRepository
    {
        private readonly string? _connectionString;

        public CadastroRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new NpgsqlConnection(_connectionString);

        public async Task<ResponseDtoWithData<Cadastro>> GetAllAsync()
        {
            try
            {
                using var conn = Connection;
                string sql = "SELECT * FROM Cadastros order by id";
                var result = await conn.QueryAsync<Cadastro>(sql);

                return new ResponseDtoWithData<Cadastro>
                {
                    IsOk = true,
                    Data = result.ToList()
                };
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<Cadastro>
                {
                    IsOk = false,
                    Error = $"Erro ao buscar cadastros: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDtoWithData<Cadastro>> GetByIdAsync(int id)
        {
            var response = new ResponseDtoWithData<Cadastro>();

            try
            {
                using var conn = Connection;

                var sql = @"SELECT * FROM Cadastros WHERE Id=@Id;
                    SELECT * FROM Dependentes WHERE CadastroId=@Id;";

                using var multi = await conn.QueryMultipleAsync(sql, new { Id = id });

                var cadastro = await multi.ReadFirstOrDefaultAsync<Cadastro>();

                if (cadastro == null)
                {
                    response.IsOk = false;
                    response.Error = "Cadastro não encontrado";
                    response.Data = null;
                    return response;
                }

                cadastro.DependentesNavigation = (await multi.ReadAsync<Dependente>()).ToList();

                response.IsOk = true;
                response.Data = new List<Cadastro> { cadastro };
                return response;
            }
            catch (Exception ex)
            {
                response.IsOk = false;
                response.Error = ex.Message;
                response.Data = null;
                return response;
            }
        }

        public async Task<ResponseDtoWithData<int>> InsertAsync(Cadastro cadastro)
        {
            try
            {
                using var conn = Connection;
                string sql = @"
                            INSERT INTO Cadastros 
                                (Nome, SobreNome, Email, Celular, Rg, Cpf, 
                                 Cep, Rua, Numero, Bairro, Cidade, Estado, Complemento, 
                                 DataNascimento, DataCadastro) 
                            VALUES 
                                (@Nome, @SobreNome, @Email, @Celular, @Rg, @Cpf, 
                                 @Cep, @Rua, @Numero, @Bairro, @Cidade, @Estado, @Complemento, 
                                 @DataNascimento, @DataCadastro)
                            RETURNING Id";

                var id = await conn.ExecuteScalarAsync<int>(sql, cadastro);

                return new ResponseDtoWithData<int>
                {
                    IsOk = true,
                    Data = new List<int> { id }
                };
            }
            catch (Exception ex)
            {
                var erro = "";

                if (ex.HResult == -2147467259)
                    erro = "Já existe um registro cadastrado com este número de celular.";
                else
                    erro = ex.Message;


                    return new ResponseDtoWithData<int>
                    {
                        IsOk = false,
                        Error = $"Erro ao inserir cadastro: {erro}"
                    };
            }
        }

        public async Task<ResponseDto> UpdateAsync(Cadastro cadastro)
        {

            using var conn = Connection;
            conn.Open(); //sem isso, BeginTransaction trava dapper nao sabe abrir
            using var tran = conn.BeginTransaction();
            
            try
            {


                // Atualiza cadastro com campos de endereço separados
                string sqlCadastro = @"
                UPDATE Cadastros SET 
                    Nome=@Nome,
                    SobreNome=@SobreNome,
                    Email=@Email, 
                    Celular=@Celular, 
                    Rg=@Rg, 
                    Cpf=@Cpf,
                    Cep=@Cep,
                    Rua=@Rua,
                    Numero=@Numero,
                    Bairro=@Bairro,
                    Cidade=@Cidade,
                    Estado=@Estado,
                    Complemento=@Complemento,
                    DataNascimento=@DataNascimento, 
                    DataResposta=@DataResposta, 
                    Respondido=@Respondido,
                    Textuais=@Textuais,
                    Dependentes=@Dependentes
                WHERE Id=@Id";

                var depend = cadastro.DependentesNavigation.Count > 0;
                cadastro.Dependentes = depend;

                await conn.ExecuteAsync(sqlCadastro, cadastro, tran);

                // Remove dependentes antigos
                await conn.ExecuteAsync(
                    "DELETE FROM Dependentes WHERE CadastroId=@Id",
                    new { cadastro.Id },
                    tran
                );

                // Insere dependentes novos
                string sqlDep = @"INSERT INTO Dependentes 
                         (CadastroId, Nome, Cpf, Sexo, EstadoCivil, GrauParentesco, DataNascimento)
                         VALUES 
                         (@CadastroId, @Nome, @Cpf, @Sexo, @EstadoCivil, @GrauParentesco, @DataNascimento)";

                foreach (var dep in cadastro.DependentesNavigation)
                {
                    dep.Cadastroid = cadastro.Id;
                    await conn.ExecuteAsync(sqlDep, dep, tran);
                }

                tran.Commit();
                return new ResponseDto { IsOk = true };
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new ResponseDto { IsOk = false, Error = ex.Message };
            }

        }
        //Error = $"Erro ao atualizar cadastro Id={cadastro.Id}: {ex.Message}"
        public async Task<ResponseDto> DeleteAsync(int id)
        {
            try
            {
                using var conn = Connection;
                string sql = "DELETE FROM Cadastros WHERE Id=@Id";
                await conn.ExecuteAsync(sql, new { Id = id });

                return new ResponseDto { IsOk = true };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    IsOk = false,
                    Error = $"Erro ao excluir cadastro Id={id}: {ex.Message}"
                };
            }
        }
    }
}