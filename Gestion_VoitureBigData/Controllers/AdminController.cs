using Gestion_VoitureBigData.Models;
using Gestion_VoitureBigData.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_VoitureBigData.Controllers
{
    public class AdminController : Controller
    {
        private readonly INeo4jService _neo4jService;
        private readonly IConfiguration _configuration;

        public AdminController(INeo4jService neo4jService, IConfiguration configuration)
        {
            _neo4jService = neo4jService;
            _configuration = configuration;
        }

        // Check if admin is logged in
        private bool IsAdminLoggedIn()
        {
            return HttpContext.Session.GetString("IsAdmin") == "true";
        }

        // GET: /Admin/Login
        public IActionResult Login()
        {
            if (IsAdminLoggedIn())
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        // POST: /Admin/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            var adminUsername = _configuration["Admin:Username"] ?? "admin";
            var adminPassword = _configuration["Admin:Password"] ?? "admin123";

            if (username == adminUsername && password == adminPassword)
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                HttpContext.Session.SetString("AdminUsername", username);
                TempData["Success"] = "Bienvenue Administrateur!";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Identifiants invalides";
            return View();
        }

        // GET: /Admin/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAdmin");
            HttpContext.Session.Remove("AdminUsername");
            TempData["Success"] = "Déconnexion réussie";
            return RedirectToAction("Login");
        }

        // GET: /Admin
        public async Task<IActionResult> Index()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            var vehicules = await _neo4jService.GetAllVehiculesAsync();
            var reservations = await _neo4jService.GetAllReservationsAsync();
            var clients = await _neo4jService.GetAllClientsAsync();

            ViewBag.TotalVehicules = vehicules.Count;
            ViewBag.VehiculesDisponibles = vehicules.Count(v => v.Disponible);
            ViewBag.TotalReservations = reservations.Count;
            ViewBag.ReservationsEnAttente = reservations.Count(r => r.Statut == "En attente");
            ViewBag.TotalClients = clients.Count;

            return View();
        }

        #region Gestion des Véhicules

        // GET: /Admin/Vehicules
        public async Task<IActionResult> Vehicules()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            var vehicules = await _neo4jService.GetAllVehiculesAsync();
            return View(vehicules);
        }

        // GET: /Admin/CreateVehicule
        public IActionResult CreateVehicule()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            return View(new Vehicule { Annee = DateTime.Now.Year, Disponible = true });
        }

        // POST: /Admin/CreateVehicule
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateVehicule(Vehicule vehicule)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            if (string.IsNullOrEmpty(vehicule.Marque) || string.IsNullOrEmpty(vehicule.Modele))
            {
                TempData["Error"] = "La marque et le modèle sont obligatoires";
                return View(vehicule);
            }

            await _neo4jService.CreateVehiculeAsync(vehicule);
            TempData["Success"] = "Véhicule ajouté avec succès";
            return RedirectToAction("Vehicules");
        }

        // GET: /Admin/EditVehicule/5
        public async Task<IActionResult> EditVehicule(string id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var vehicule = await _neo4jService.GetVehiculeByIdAsync(id);
            if (vehicule == null)
            {
                return NotFound();
            }

            return View(vehicule);
        }

        // POST: /Admin/EditVehicule
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditVehicule(Vehicule vehicule)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            if (string.IsNullOrEmpty(vehicule.Marque) || string.IsNullOrEmpty(vehicule.Modele))
            {
                TempData["Error"] = "La marque et le modèle sont obligatoires";
                return View(vehicule);
            }

            await _neo4jService.UpdateVehiculeAsync(vehicule);
            TempData["Success"] = "Véhicule modifié avec succès";
            return RedirectToAction("Vehicules");
        }

        // POST: /Admin/DeleteVehicule/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVehicule(string id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            try
            {
                await _neo4jService.DeleteVehiculeAsync(id);
                TempData["Success"] = "Véhicule supprimé avec succès";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erreur lors de la suppression: " + ex.Message;
            }

            return RedirectToAction("Vehicules");
        }

        #endregion

        #region Gestion des Réservations

        // GET: /Admin/Reservations
        public async Task<IActionResult> Reservations()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            var reservations = await _neo4jService.GetAllReservationsAsync();
            return View(reservations);
        }

        // POST: /Admin/UpdateStatut
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatut(string id, string statut)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            try
            {
                await _neo4jService.UpdateReservationStatutAsync(id, statut);
                TempData["Success"] = "Statut mis à jour";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erreur: " + ex.Message;
            }

            return RedirectToAction("Reservations");
        }

        // POST: /Admin/DeleteReservation/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReservation(string id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            try
            {
                await _neo4jService.DeleteReservationAsync(id);
                TempData["Success"] = "Réservation supprimée";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erreur: " + ex.Message;
            }

            return RedirectToAction("Reservations");
        }

        #endregion

        #region Gestion des Clients

        // GET: /Admin/Clients
        public async Task<IActionResult> Clients()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            var clients = await _neo4jService.GetAllClientsAsync();
            return View(clients);
        }

        // GET: /Admin/ClientDetails/5
        public async Task<IActionResult> ClientDetails(string id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var client = await _neo4jService.GetClientByIdAsync(id);
            if (client == null)
            {
                return NotFound();
            }

            // Get client's reservations history
            var reservations = await _neo4jService.GetReservationsByClientIdAsync(id);
            ViewBag.Reservations = reservations;

            return View(client);
        }

        // GET: /Admin/EditClient/5
        public async Task<IActionResult> EditClient(string id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var client = await _neo4jService.GetClientByIdAsync(id);
            if (client == null)
            {
                return NotFound();
            }

            return View(client);
        }

        // POST: /Admin/EditClient
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditClient(Client client)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            if (string.IsNullOrEmpty(client.Nom) || string.IsNullOrEmpty(client.Email))
            {
                TempData["Error"] = "Le nom et l'email sont obligatoires";
                return View(client);
            }

            try
            {
                await _neo4jService.UpdateClientAsync(client);
                TempData["Success"] = "Client modifié avec succès";
                return RedirectToAction("Clients");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erreur lors de la modification: " + ex.Message;
                return View(client);
            }
        }

        // POST: /Admin/DeleteClient/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteClient(string id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            try
            {
                await _neo4jService.DeleteClientAsync(id);
                TempData["Success"] = "Client supprimé définitivement";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erreur lors de la suppression: " + ex.Message;
            }

            return RedirectToAction("Clients");
        }

        // POST: /Admin/ResetPassword/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            try
            {
                // Generate a random password
                var newPassword = GenerateRandomPassword(10);
                await _neo4jService.ResetPasswordAsync(id, newPassword);
                TempData["Success"] = $"Mot de passe réinitialisé avec succès. Nouveau mot de passe: {newPassword}";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erreur lors de la réinitialisation: " + ex.Message;
            }

            return RedirectToAction("ClientDetails", new { id });
        }

        private static string GenerateRandomPassword(int length)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        #endregion
    }
}
