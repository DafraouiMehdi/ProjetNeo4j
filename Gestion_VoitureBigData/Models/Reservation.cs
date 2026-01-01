namespace Gestion_VoitureBigData.Models
{
    public class Reservation
    {
        public string Id { get; set; } = string.Empty;
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public string Statut { get; set; } = "En attente";
        public decimal PrixTotal { get; set; }
        
        // Navigation properties
        public Client? Client { get; set; }
        public Vehicule? Vehicule { get; set; }
        
        // Foreign keys (for display)
        public string ClientId { get; set; } = string.Empty;
        public string VehiculeId { get; set; } = string.Empty;
    }
}
