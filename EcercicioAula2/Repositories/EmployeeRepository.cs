using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EcercicioAula2.Entities;

namespace EcercicioAula2.Repositories
{
    public class EmployeeRepository
    {
        //Atributo para armazenar os funcionários
        private readonly string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DBExercicioAula2;Integrated Security=True;";
        //Método para adicionar um funcionário ao banco de dados
        public void Add(Employee employee)
        {
            var query = @"INSERT INTO EMPLOYEES(Id, Nome, Matricula, Cpf, DataAdmissao) 
                          VALUES (@Id, @Nome, @Matricula, @Cpf, @DataAdmissao)";
            //Conectar ao banco de dados
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Execute(query, employee);
            }
        }
        public void Update(Employee employee)
        {
            var query = @"UPDATE EMPLOYEES SET NOME = @Nome, MATRICULA = @Matricula, CPF = @Cpf, DATAADMISSAO = @DataAdmissao 
                          WHERE ID = @Id";
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Execute(query, employee);
            }
        }
        public void Delete(Employee employee)
        {
            var query = @"DELETE FROM EMPLOYEES WHERE ID = @Id";

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Execute(query, new { @Id = id });
            }
        }
        public List<Employee> QueryAll()
        {
            var query = @"SELECT ID, NOME, MATRICULA, CPF, DATAADMISSAO 
                        FROM EMPLOYEES ORDER BY DATAADMISSAO ASC";
            using (var connection = new SqlConnection(connectionString))
            {
             return connection.Query<Employee>(query).ToList();
            }
        }
    }
}
