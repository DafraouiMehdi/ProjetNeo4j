using Gestion_VoitureBigData.Models;
using Gestion_VoitureBigData.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_VoitureBigData.Controllers
{
    public class ClientController : Controller
    {
        private readonly INeo4jService _neo4jService;

        public ClientController(INeo4jService neo4jService)
        {
            _neo4jService = neo4jService;
        }

        // GET: /Client/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Client/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                TempData["Error"] = "Veuillez entrer votre email";
                return View();
            }

            var client = await _neo4jService.GetClientByEmailAsync(email);
            
            if (client == null)
            {
                TempData["Error"] = "Aucun compte trouvé avec cet email. Veuillez vous inscrire.";
                return RedirectToAction("Register");
            }

            // Store client info in session
            HttpContext.Session.SetString("ClientId", client.Id);
            HttpContext.Session.SetString("ClientNom", client.Nom);
            HttpContext.Session.SetString("ClientEmail", client.Email);

            TempData["Success"] = $"Bienvenue, {client.Nom}!";
            return RedirectToAction("Index", "Vehicules");
        }

        // GET: /Client/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Client/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Client client)
        {
            if (string.IsNullOrEmpty(client.Nom) || string.IsNullOrEmpty(client.Email))
            {
                TempData["Error"] = "Veuillez remplir tous les champs obligatoires";
                return View(client);
            }

            // Check if email already exists
            var existing = await _neo4jService.GetClientByEmailAsync(client.Email);
            if (existing != null)
            {
                TempData["Error"] = "Cet email est déjà utilisé";
                return View(client);
            }

            var newClient = await _neo4jService.CreateClientAsync(client);

            // Store client info in session
            HttpContext.Session.SetString("ClientId", newClient.Id);
            HttpContext.Session.SetString("ClientNom", newClient.Nom);
            HttpContext.Session.SetString("ClientEmail", newClient.Email);

            TempData["Success"] = "Inscription réussie! Bienvenue, " + newClient.Nom;
            return RedirectToAction("Index", "Vehicules");
        }

        // GET: /Client/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "Vous êtes déconnecté";
            return RedirectToAction("Index", "Home");
        }

        // GET: /Client/Profile
        public async Task<IActionResult> Profile()
        {
            var clientId = HttpContext.Session.GetString("ClientId");
            
            if (string.IsNullOrEmpty(clientId))
            {
                return RedirectToAction("Login");
            }

            var client = await _neo4jService.GetClientByIdAsync(clientId);
            return View(client);
        }
    }
}
