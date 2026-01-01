namespace Gestion_VoitureBigData.Models
{
    public class Vehicule
    {
        public string Id { get; set; } = string.Empty;
        public string Marque { get; set; } = string.Empty;
        public string Modele { get; set; } = string.Empty;
        public int Annee { get; set; }
        public decimal PrixParJour { get; set; }
        public bool Disponible { get; set; } = true;
        public string ImageUrl { get; set; } = string.Empty;
        public string Couleur { get; set; } = string.Empty;
        public string TypeCarburant { get; set; } = string.Empty;
    }
}
