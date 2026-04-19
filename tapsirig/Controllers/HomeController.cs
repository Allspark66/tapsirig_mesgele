using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using tapsirig.Models;
using System.Collections.Generic;
using System.Diagnostics;

namespace tapsirig.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            List<Rezervasyon> rezervler = new List<Rezervasyon>();
            using(var connection = new SqliteConnection(@"Data Source=C:\Users\Memmedov\Documents\projects\c#\seminar_tapsirigi\tapsirig\rezervasyonlar.db"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, OtaqNo, Tarix, Saat FROM Rezervasyonlar";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rezervler.Add(new Rezervasyon
                        {
                            Id = reader.GetInt32(0),
                            OtaqNo = reader.GetString(1),
                            Tarix = reader.GetString(2),
                            Saat = reader.GetString(3)
                        });
                    }
                }
            }
            return View(rezervler);
        }
        [HttpPost]
        public IActionResult Elave_et(Rezervasyon yeniRezervasyon)
        {
            using (var connection = new SqliteConnection(@"Data Source=C:\Users\Memmedov\Documents\projects\c#\seminar_tapsirigi\tapsirig\rezervasyonlar.db"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Rezervasyonlar (OtaqNo, Tarix, Saat) VALUES (@otaq, @tarix, @saat)";
                command.Parameters.AddWithValue("@otaq", yeniRezervasyon.OtaqNo);
                command.Parameters.AddWithValue("@tarix", yeniRezervasyon.Tarix);
                command.Parameters.AddWithValue("@saat", yeniRezervasyon.Saat);

                command.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Sil(int id)
        {
            using (var connection = new SqliteConnection(@"Data Source=C:\Users\Memmedov\Documents\projects\c#\seminar_tapsirigi\tapsirig\rezervasyonlar.db"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Rezervasyonlar WHERE Id = @id";
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        public IActionResult Redakte_et(int id)
        {
            Rezervasyon rezerv = null;
            using (var connection = new SqliteConnection(@"Data Source=C:\Users\Memmedov\Documents\projects\c#\seminar_tapsirigi\tapsirig\rezervasyonlar.db"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, OtaqNo, Tarix, Saat FROM Rezervasyonlar WHERE Id = @id";
                command.Parameters.AddWithValue("@id", id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        rezerv = new Rezervasyon
                        {
                            Id = reader.GetInt32(0),
                            OtaqNo = reader.GetString(1),
                            Tarix = reader.GetString(2),
                            Saat = reader.GetString(3)
                        };
                    }
                }
            }
            return View(rezerv);
        }

        [HttpPost]
        public IActionResult Yenile(Rezervasyon rezerv)
        {
            using (var connection = new SqliteConnection(@"Data Source=C:\Users\Memmedov\Documents\projects\c#\seminar_tapsirigi\tapsirig\rezervasyonlar.db"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "UPDATE Rezervasyonlar SET OtaqNo=@otaq, Tarix=@tarix, Saat=@saat WHERE Id=@id";
                command.Parameters.AddWithValue("@otaq", rezerv.OtaqNo);
                command.Parameters.AddWithValue("@tarix", rezerv.Tarix);
                command.Parameters.AddWithValue("@saat", rezerv.Saat);
                command.Parameters.AddWithValue("@id", rezerv.Id);
                command.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}