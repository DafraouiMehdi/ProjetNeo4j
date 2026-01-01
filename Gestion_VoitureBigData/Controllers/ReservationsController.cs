using Gestion_VoitureBigData.Models;
using Gestion_VoitureBigData.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_VoitureBigData.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly INeo4jService _neo4jService;

        public ReservationsController(INeo4jService neo4jService)
        {
            _neo4jService = neo4jService;
        }

        // GET: /Reservations
        public async Task<IActionResult> Index()
        {
            var clientId = HttpContext.Session.GetString("ClientId");
            
            if (string.IsNullOrEmpty(clientId))
            {
                return RedirectToAction("Login", "Client");
            }

            var reservations = await _neo4jService.GetReservationsByClientIdAsync(clientId);
            return View(reservations);
        }

        // GET: /Reservations/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var reservation = await _neo4jService.GetReservationByIdAsync(id);
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        // POST: /Reservations/Annuler/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(string id)
        {
            try
            {
                await _neo4jService.UpdateReservationStatutAsync(id, "Annulée");
                TempData["Success"] = "Réservation annulée avec succès";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erreur lors de l'annulation: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
