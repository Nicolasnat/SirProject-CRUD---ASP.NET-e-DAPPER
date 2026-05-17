using Dapper;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Data;
using CRUD_Dapper.Models;

namespace CRUD_Dapper.Controllers
{
    public class PessoasController : Controller
    {

        private readonly string ConnectionString = "User ID=postgres;Password=postgres;Host=localhost;Port=5432;Database=PessoasDB;";
        public IActionResult Index()
        {
            IDbConnection con;

            try
            {
                string selecaoQuery = "SELECT * FROM Pessoas";
                con = new NpgsqlConnection(ConnectionString);
                con.Open();
                IEnumerable<Pessoas> listaPessoas = con.Query<Pessoas>(selecaoQuery).ToList();
                return View(listaPessoas);
            }
            catch(Exception ex)
            {
                throw ex;
            } 
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Pessoas pessoas)
        {
            if (ModelState.IsValid)
            {
                IDbConnection con;

                try
                {
                    string insercaoQuery = "INSERT INTO Pessoas (nome, idade, peso) VALUES (@Nome, @Idade, @Peso)";
                    con = new NpgsqlConnection(ConnectionString);
                    con.Open();
                    con.Execute(insercaoQuery, pessoas);
                    con.Close();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }

            return View(pessoas);

        }

        [HttpGet]
        public IActionResult Edit(int pessoaid)
        {
            IDbConnection con;

            try
            {
                string selecaoQuery = "SELECT * FROM Pessoas WHERE pessoaid = @PessoaId";
                con = new NpgsqlConnection(ConnectionString);
                con.Open();
                Pessoas pessoas = con.Query<Pessoas>(selecaoQuery, new { PessoaId = pessoaid }).FirstOrDefault();
                con.Close();

                return View(pessoas);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        public IActionResult Edit(int pessoaid, Pessoas pessoas)
        {
            if(pessoaid != pessoas.PessoaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                IDbConnection con;

                try
                {
                    con = new NpgsqlConnection(ConnectionString);
                    string atualizarQuery = "UPDATE Pessoas SET nome=@Nome, idade=@Idade, peso=@Peso WHERE pessoaid=@PessoaId";
                    con.Open();
                    con.Execute(atualizarQuery, pessoas);
                    con.Close();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                { 
                    throw ex;
                }
            }

            return View(pessoas);
        }

        [HttpPost]
        public IActionResult Delete (int PessoaId)
        {
            IDbConnection con;

            try
            {
                string ExcluirQuery = "DELETE FROM Pessoas WHERE pessoaid=@PessoaId";
                con = new NpgsqlConnection(ConnectionString);

                con.Open();
                con.Execute(ExcluirQuery, new { pessoaid = PessoaId });
                con.Close();
                return RedirectToAction(nameof(Index));
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }

}
