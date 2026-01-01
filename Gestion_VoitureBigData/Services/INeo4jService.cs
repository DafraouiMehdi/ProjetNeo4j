using Gestion_VoitureBigData.Models;

namespace Gestion_VoitureBigData.Services
{
    public interface INeo4jService : IDisposable
    {
        // Clients
        Task<List<Client>> GetAllClientsAsync();
        Task<Client?> GetClientByIdAsync(string id);
        Task<Client?> GetClientByEmailAsync(string email);
        Task<Client> CreateClientAsync(Client client);
        Task<Client> UpdateClientAsync(Client client);
        Task DeleteClientAsync(string id);
        Task ResetPasswordAsync(string id, string newPassword);

        // Véhicules
        Task<List<Vehicule>> GetAllVehiculesAsync();
        Task<List<Vehicule>> GetVehiculesDisponiblesAsync();
        Task<Vehicule?> GetVehiculeByIdAsync(string id);
        Task<Vehicule> CreateVehiculeAsync(Vehicule vehicule);
        Task<Vehicule> UpdateVehiculeAsync(Vehicule vehicule);
        Task DeleteVehiculeAsync(string id);

        // Réservations
        Task<List<Reservation>> GetAllReservationsAsync();
        Task<List<Reservation>> GetReservationsByClientIdAsync(string clientId);
        Task<Reservation?> GetReservationByIdAsync(string id);
        Task<Reservation> CreateReservationAsync(string clientId, string vehiculeId, DateTime dateDebut, DateTime dateFin);
        Task<Reservation> UpdateReservationStatutAsync(string id, string statut);
        Task DeleteReservationAsync(string id);

        // Initialization
        Task InitializeDatabaseAsync();
    }
}
