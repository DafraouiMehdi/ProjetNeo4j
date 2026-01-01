using Gestion_VoitureBigData.Models;
using Neo4j.Driver;

namespace Gestion_VoitureBigData.Services
{
    public class Neo4jService : INeo4jService
    {
        private readonly IDriver _driver;
        private readonly string _database;
        private bool _disposed;

        public Neo4jService(IConfiguration configuration)
        {
            var uri = configuration["Neo4j:Uri"] ?? "bolt://localhost:7687";
            var user = configuration["Neo4j:User"] ?? "neo4j";
            var password = configuration["Neo4j:Password"] ?? "neo4jneo4j";
            _database = configuration["Neo4j:Database"] ?? "neo4j";
            
            _driver = GraphDatabase.Driver(uri, AuthTokens.Basic(user, password));
        }

        private IAsyncSession GetSession() => _driver.AsyncSession(o => o.WithDatabase(_database));

        public void Dispose()
        {
            if (!_disposed)
            {
                _driver?.Dispose();
                _disposed = true;
            }
        }

        #region Clients

        public async Task<List<Client>> GetAllClientsAsync()
        {
            await using var session = GetSession();
            var result = await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync("MATCH (c:Client) RETURN c");
                var records = await cursor.ToListAsync();
                return records.Select(r => MapToClient(r["c"].As<INode>())).ToList();
            });
            return result;
        }

        public async Task<Client?> GetClientByIdAsync(string id)
        {
            await using var session = GetSession();
            var result = await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(
                    "MATCH (c:Client {id: $id}) RETURN c",
                    new { id });
                var records = await cursor.ToListAsync();
                var record = records.FirstOrDefault();
                return record != null ? MapToClient(record["c"].As<INode>()) : null;
            });
            return result;
        }

        public async Task<Client?> GetClientByEmailAsync(string email)
        {
            await using var session = GetSession();
            var result = await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(
                    "MATCH (c:Client {email: $email}) RETURN c",
                    new { email });
                var records = await cursor.ToListAsync();
                var record = records.FirstOrDefault();
                return record != null ? MapToClient(record["c"].As<INode>()) : null;
            });
            return result;
        }

        public async Task<Client> CreateClientAsync(Client client)
        {
            client.Id = Guid.NewGuid().ToString();
            await using var session = GetSession();
            await session.ExecuteWriteAsync(async tx =>
            {
                await tx.RunAsync(
                    @"CREATE (c:Client {id: $id, nom: $nom, email: $email, telephone: $telephone, motDePasse: $motDePasse})",
                    new { id = client.Id, nom = client.Nom, email = client.Email, telephone = client.Telephone, motDePasse = client.MotDePasse });
            });
            return client;
        }

        public async Task<Client> UpdateClientAsync(Client client)
        {
            await using var session = GetSession();
            await session.ExecuteWriteAsync(async tx =>
            {
                await tx.RunAsync(
                    @"MATCH (c:Client {id: $id})
                      SET c.nom = $nom, c.email = $email, c.telephone = $telephone, c.motDePasse = $motDePasse",
                    new { id = client.Id, nom = client.Nom, email = client.Email, telephone = client.Telephone, motDePasse = client.MotDePasse });
            });
            return client;
        }

        public async Task DeleteClientAsync(string id)
        {
            await using var session = GetSession();
            await session.ExecuteWriteAsync(async tx =>
            {
                await tx.RunAsync(
                    @"MATCH (c:Client {id: $id})
                      OPTIONAL MATCH (c)-[r]-()
                      DELETE r, c",
                    new { id });
            });
        }

        public async Task ResetPasswordAsync(string id, string newPassword)
        {
            await using var session = GetSession();
            await session.ExecuteWriteAsync(async tx =>
            {
                await tx.RunAsync(
                    @"MATCH (c:Client {id: $id})
                      SET c.motDePasse = $motDePasse",
                    new { id, motDePasse = newPassword });
            });
        }

        private static Client MapToClient(INode node)
        {
            return new Client
            {
                Id = node["id"].As<string>(),
                Nom = node["nom"].As<string>(),
                Email = node["email"].As<string>(),
                Telephone = node["telephone"].As<string>(),
                MotDePasse = node.Properties.ContainsKey("motDePasse") ? node["motDePasse"].As<string>() : string.Empty
            };
        }

        #endregion

        #region Véhicules

        public async Task<List<Vehicule>> GetAllVehiculesAsync()
        {
            await using var session = GetSession();
            var result = await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync("MATCH (v:Vehicule) RETURN v");
                var records = await cursor.ToListAsync();
                return records.Select(r => MapToVehicule(r["v"].As<INode>())).ToList();
            });
            return result;
        }

        public async Task<List<Vehicule>> GetVehiculesDisponiblesAsync()
        {
            await using var session = GetSession();
            var result = await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync("MATCH (v:Vehicule {disponible: true}) RETURN v");
                var records = await cursor.ToListAsync();
                return records.Select(r => MapToVehicule(r["v"].As<INode>())).ToList();
            });
            return result;
        }

        public async Task<Vehicule?> GetVehiculeByIdAsync(string id)
        {
            await using var session = GetSession();
            var result = await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(
                    "MATCH (v:Vehicule {id: $id}) RETURN v",
                    new { id });
                var records = await cursor.ToListAsync();
                var record = records.FirstOrDefault();
                return record != null ? MapToVehicule(record["v"].As<INode>()) : null;
            });
            return result;
        }

        public async Task<Vehicule> CreateVehiculeAsync(Vehicule vehicule)
        {
            vehicule.Id = Guid.NewGuid().ToString();
            await using var session = GetSession();
            await session.ExecuteWriteAsync(async tx =>
            {
                await tx.RunAsync(
                    @"CREATE (v:Vehicule {
                        id: $id, marque: $marque, modele: $modele, annee: $annee,
                        prixParJour: $prixParJour, disponible: $disponible, 
                        imageUrl: $imageUrl, couleur: $couleur, typeCarburant: $typeCarburant
                    })",
                    new
                    {
                        id = vehicule.Id,
                        marque = vehicule.Marque,
                        modele = vehicule.Modele,
                        annee = vehicule.Annee,
                        prixParJour = (double)vehicule.PrixParJour,
                        disponible = vehicule.Disponible,
                        imageUrl = vehicule.ImageUrl,
                        couleur = vehicule.Couleur,
                        typeCarburant = vehicule.TypeCarburant
                    });
            });
            return vehicule;
        }

        public async Task<Vehicule> UpdateVehiculeAsync(Vehicule vehicule)
        {
            await using var session = GetSession();
            await session.ExecuteWriteAsync(async tx =>
            {
                await tx.RunAsync(
                    @"MATCH (v:Vehicule {id: $id})
                      SET v.marque = $marque, v.modele = $modele, v.annee = $annee,
                          v.prixParJour = $prixParJour, v.disponible = $disponible,
                          v.imageUrl = $imageUrl, v.couleur = $couleur, v.typeCarburant = $typeCarburant",
                    new
                    {
                        id = vehicule.Id,
                        marque = vehicule.Marque,
                        modele = vehicule.Modele,
                        annee = vehicule.Annee,
                        prixParJour = (double)vehicule.PrixParJour,
                        disponible = vehicule.Disponible,
                        imageUrl = vehicule.ImageUrl,
                        couleur = vehicule.Couleur,
                        typeCarburant = vehicule.TypeCarburant
                    });
            });
            return vehicule;
        }

        public async Task DeleteVehiculeAsync(string id)
        {
            await using var session = GetSession();
            await session.ExecuteWriteAsync(async tx =>
            {
                await tx.RunAsync(
                    @"MATCH (v:Vehicule {id: $id})
                      OPTIONAL MATCH (v)<-[r]-()
                      DELETE r, v",
                    new { id });
            });
        }

        private static Vehicule MapToVehicule(INode node)
        {
            return new Vehicule
            {
                Id = node["id"].As<string>(),
                Marque = node["marque"].As<string>(),
                Modele = node["modele"].As<string>(),
                Annee = node["annee"].As<int>(),
                PrixParJour = (decimal)node["prixParJour"].As<double>(),
                Disponible = node["disponible"].As<bool>(),
                ImageUrl = node["imageUrl"].As<string>() ?? "",
                Couleur = node["couleur"].As<string>() ?? "",
                TypeCarburant = node["typeCarburant"].As<string>() ?? ""
            };
        }

        #endregion

        #region Réservations

        public async Task<List<Reservation>> GetAllReservationsAsync()
        {
            await using var session = GetSession();
            var result = await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(
                    @"MATCH (c:Client)-[:EFFECTUE]->(r:Reservation)-[:CONCERNE]->(v:Vehicule)
                      RETURN r, c, v
                      ORDER BY r.dateDebut DESC");
                var records = await cursor.ToListAsync();
                return records.Select(record => MapToReservation(
                    record["r"].As<INode>(),
                    record["c"].As<INode>(),
                    record["v"].As<INode>()
                )).ToList();
            });
            return result;
        }

        public async Task<List<Reservation>> GetReservationsByClientIdAsync(string clientId)
        {
            await using var session = GetSession();
            var result = await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(
                    @"MATCH (c:Client {id: $clientId})-[:EFFECTUE]->(r:Reservation)-[:CONCERNE]->(v:Vehicule)
                      RETURN r, c, v
                      ORDER BY r.dateDebut DESC",
                    new { clientId });
                var records = await cursor.ToListAsync();
                return records.Select(record => MapToReservation(
                    record["r"].As<INode>(),
                    record["c"].As<INode>(),
                    record["v"].As<INode>()
                )).ToList();
            });
            return result;
        }

        public async Task<Reservation?> GetReservationByIdAsync(string id)
        {
            await using var session = GetSession();
            var result = await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(
                    @"MATCH (c:Client)-[:EFFECTUE]->(r:Reservation {id: $id})-[:CONCERNE]->(v:Vehicule)
                      RETURN r, c, v",
                    new { id });
                var records = await cursor.ToListAsync();
                var record = records.FirstOrDefault();
                return record != null ? MapToReservation(
                    record["r"].As<INode>(),
                    record["c"].As<INode>(),
                    record["v"].As<INode>()
                ) : null;
            });
            return result;
        }

        public async Task<Reservation> CreateReservationAsync(string clientId, string vehiculeId, DateTime dateDebut, DateTime dateFin)
        {
            var id = Guid.NewGuid().ToString();
            var vehicule = await GetVehiculeByIdAsync(vehiculeId);
            var days = (dateFin - dateDebut).Days;
            var prixTotal = vehicule != null ? vehicule.PrixParJour * days : 0;

            await using var session = GetSession();
            await session.ExecuteWriteAsync(async tx =>
            {
                // Create reservation and relationships
                await tx.RunAsync(
                    @"MATCH (c:Client {id: $clientId})
                      MATCH (v:Vehicule {id: $vehiculeId})
                      CREATE (r:Reservation {
                          id: $id, 
                          dateDebut: $dateDebut, 
                          dateFin: $dateFin, 
                          statut: $statut,
                          prixTotal: $prixTotal
                      })
                      CREATE (c)-[:EFFECTUE]->(r)
                      CREATE (r)-[:CONCERNE]->(v)
                      SET v.disponible = false",
                    new
                    {
                        clientId,
                        vehiculeId,
                        id,
                        dateDebut = dateDebut.ToString("yyyy-MM-dd"),
                        dateFin = dateFin.ToString("yyyy-MM-dd"),
                        statut = "En attente",
                        prixTotal = (double)prixTotal
                    });
            });

            return new Reservation
            {
                Id = id,
                DateDebut = dateDebut,
                DateFin = dateFin,
                Statut = "En attente",
                PrixTotal = prixTotal,
                ClientId = clientId,
                VehiculeId = vehiculeId
            };
        }

        public async Task<Reservation> UpdateReservationStatutAsync(string id, string statut)
        {
            await using var session = GetSession();
            await session.ExecuteWriteAsync(async tx =>
            {
                await tx.RunAsync(
                    @"MATCH (r:Reservation {id: $id})
                      SET r.statut = $statut",
                    new { id, statut });

                // If cancelled or completed, make vehicle available again
                if (statut == "Terminée" || statut == "Annulée")
                {
                    await tx.RunAsync(
                        @"MATCH (r:Reservation {id: $id})-[:CONCERNE]->(v:Vehicule)
                          SET v.disponible = true",
                        new { id });
                }
            });

            var reservation = await GetReservationByIdAsync(id);
            return reservation!;
        }

        public async Task DeleteReservationAsync(string id)
        {
            await using var session = GetSession();
            await session.ExecuteWriteAsync(async tx =>
            {
                // Make vehicle available again
                await tx.RunAsync(
                    @"MATCH (r:Reservation {id: $id})-[:CONCERNE]->(v:Vehicule)
                      SET v.disponible = true",
                    new { id });

                // Delete reservation and its relationships
                await tx.RunAsync(
                    @"MATCH (r:Reservation {id: $id})
                      OPTIONAL MATCH (r)-[rel]-()
                      DELETE rel, r",
                    new { id });
            });
        }

        private static Reservation MapToReservation(INode reservationNode, INode clientNode, INode vehiculeNode)
        {
            return new Reservation
            {
                Id = reservationNode["id"].As<string>(),
                DateDebut = DateTime.Parse(reservationNode["dateDebut"].As<string>()),
                DateFin = DateTime.Parse(reservationNode["dateFin"].As<string>()),
                Statut = reservationNode["statut"].As<string>(),
                PrixTotal = (decimal)reservationNode["prixTotal"].As<double>(),
                Client = MapToClient(clientNode),
                Vehicule = MapToVehicule(vehiculeNode),
                ClientId = clientNode["id"].As<string>(),
                VehiculeId = vehiculeNode["id"].As<string>()
            };
        }

        #endregion

        #region Initialization

        public async Task InitializeDatabaseAsync()
        {
            await using var session = GetSession();
            await session.ExecuteWriteAsync(async tx =>
            {
                // Create constraints for unique IDs
                await tx.RunAsync("CREATE CONSTRAINT IF NOT EXISTS FOR (c:Client) REQUIRE c.id IS UNIQUE");
                await tx.RunAsync("CREATE CONSTRAINT IF NOT EXISTS FOR (v:Vehicule) REQUIRE v.id IS UNIQUE");
                await tx.RunAsync("CREATE CONSTRAINT IF NOT EXISTS FOR (r:Reservation) REQUIRE r.id IS UNIQUE");

                // Create indexes
                await tx.RunAsync("CREATE INDEX IF NOT EXISTS FOR (c:Client) ON (c.email)");
                await tx.RunAsync("CREATE INDEX IF NOT EXISTS FOR (v:Vehicule) ON (v.disponible)");
            });

            // Add sample data if empty
            var vehicules = await GetAllVehiculesAsync();
            if (vehicules.Count == 0)
            {
                await CreateSampleDataAsync();
            }
        }

        private async Task CreateSampleDataAsync()
        {
            // Create sample vehicles
            var vehicules = new List<Vehicule>
            {
                new() { Marque = "Renault", Modele = "Clio", Annee = 2023, PrixParJour = 45, Couleur = "Rouge", TypeCarburant = "Essence", ImageUrl = "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=400" },
                new() { Marque = "Peugeot", Modele = "308", Annee = 2022, PrixParJour = 55, Couleur = "Bleu", TypeCarburant = "Diesel", ImageUrl = "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=400" },
                new() { Marque = "BMW", Modele = "Série 3", Annee = 2023, PrixParJour = 95, Couleur = "Noir", TypeCarburant = "Hybride", ImageUrl = "https://images.unsplash.com/photo-1555215695-3004980ad54e?w=400" },
                new() { Marque = "Mercedes", Modele = "Classe A", Annee = 2024, PrixParJour = 110, Couleur = "Blanc", TypeCarburant = "Essence", ImageUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?w=400" },
                new() { Marque = "Tesla", Modele = "Model 3", Annee = 2024, PrixParJour = 120, Couleur = "Gris", TypeCarburant = "Électrique", ImageUrl = "https://images.unsplash.com/photo-1560958089-b8a1929cea89?w=400" }
            };

            foreach (var vehicule in vehicules)
            {
                await CreateVehiculeAsync(vehicule);
            }

            // Create a sample client
            await CreateClientAsync(new Client
            {
                Nom = "Jean Dupont",
                Email = "jean.dupont@email.com",
                Telephone = "0612345678"
            });
        }

        #endregion
    }
}
