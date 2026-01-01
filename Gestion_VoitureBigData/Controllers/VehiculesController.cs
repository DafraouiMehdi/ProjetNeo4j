using Gestion_VoitureBigData.Models;
using Gestion_VoitureBigData.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_VoitureBigData.Controllers
{
    public class VehiculesController : Controller
    {
        private readonly INeo4jService _neo4jService;

        public VehiculesController(INeo4jService neo4jService)
        {
            _neo4jService = neo4jService;
        }

        // GET: /Vehicules
        public async Task<IActionResult> Index()
        {
            var vehicules = await _neo4jService.GetVehiculesDisponiblesAsync();
            return View(vehicules);
        }

        // GET: /Vehicules/Tous
        public async Task<IActionResult> Tous()
        {
            var vehicules = await _neo4jService.GetAllVehiculesAsync();
            return View("Index", vehicules);
        }

        // GET: /Vehicules/Details/5
        public async Task<IActionResult> Details(string id)
        {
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

        // GET: /Vehicules/Reserver/5
        public async Task<IActionResult> Reserver(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var vehicule = await _neo4jService.GetVehiculeByIdAsync(id);
            if (vehicule == null)
            {
                return NotFound();
            }

            ViewBag.Vehicule = vehicule;
            return View();
        }

        // POST: /Vehicules/Reserver
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reserver(string vehiculeId, DateTime dateDebut, DateTime dateFin)
        {
            // Get or create client from session
            var clientId = HttpContext.Session.GetString("ClientId");
            
            if (string.IsNullOrEmpty(clientId))
            {
                // Check if we have client info
                var clientEmail = HttpContext.Session.GetString("ClientEmail");
                if (string.IsNullOrEmpty(clientEmail))
                {
                    TempData["Error"] = "Veuillez vous connecter d'abord";
                    return RedirectToAction("Login", "Client");
                }
            }

            if (dateDebut >= dateFin)
            {
                TempData["Error"] = "La date de fin doit être après la date de début";
                return RedirectToAction("Reserver", new { id = vehiculeId });
            }

            if (dateDebut < DateTime.Today)
            {
                TempData["Error"] = "La date de début ne peut pas être dans le passé";
                return RedirectToAction("Reserver", new { id = vehiculeId });
            }

            try
            {
                await _neo4jService.CreateReservationAsync(clientId!, vehiculeId, dateDebut, dateFin);
                TempData["Success"] = "Réservation effectuée avec succès!";
                return RedirectToAction("Index", "Reservations");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erreur lors de la réservation: " + ex.Message;
                return RedirectToAction("Reserver", new { id = vehiculeId });
            }
        }
    }
}
