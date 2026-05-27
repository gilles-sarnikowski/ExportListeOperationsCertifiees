// <copyright file="ApsRepository.cs" company="Promotelec Services">
// Copyright (c) Promotelec Services. All rights reserved.
// </copyright>

namespace ExportListeOperationsCertifiees.DataAccess
{
    using System.Data;
    using Microsoft.Data.SqlClient;

    /// <summary>
    /// Classe ApsRepository.
    /// </summary>
    /// <param name="connectionString">Chaine de connexion.</param>
    public class ApsRepository(string connectionString)
    {
        /// <summary>
        /// Chaine de connexion.
        /// </summary>
        private readonly string connectionString = connectionString;

        /// <summary>
        /// Renvoie la liste des dossiers pour générer la liste des opérations certifiées.
        /// </summary>
        /// <returns>Liste de dossiers.</returns>
        public IEnumerable<Entites.Dossier> ListeDossiersPourListeOperationsCertifiees()
        {
            List<Entites.Dossier> retour = [];

            using SqlConnection connection = new(this.connectionString);
            using SqlCommand command = new("ps_ListeDossiersPourListeOperationsCertifiees", connection);
            command.CommandType = CommandType.StoredProcedure;
            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                retour.Add(new Entites.Dossier()
                {
                    IdentifiantAPS = reader["IdentifiantAPS"].ToString() ?? string.Empty,
                    NomOperation = reader["NomOperation"].ToString() ?? string.Empty,
                    TypeOperation = reader["TypeOperation"].ToString() ?? string.Empty,
                    TypologieBatiment = reader["TypologieBatiment"].ToString() ?? string.Empty,
                    NombreBatiments = (int)reader["NombreBatiments"],
                    NombreLogements = (int)reader["NombreLogements"],
                    CodePostalOperation = reader["CodePostalOperation"].ToString() ?? string.Empty,
                    VilleOperation = reader["VilleOperation"].ToString() ?? string.Empty,
                    VersionReferentielLabel = reader["VersionReferentielLabel"].ToString() ?? string.Empty,
                    NiveauAtteint = reader["NiveauAtteint"].ToString() ?? string.Empty,
                    Options = reader["Options"].ToString() ?? string.Empty,
                    NomClient = reader["NomClient"].ToString() ?? string.Empty,
                    CodePostalClient = reader["CodePostalClient"].ToString() ?? string.Empty,
                    VilleClient = reader["VilleClient"].ToString() ?? string.Empty,
                });
            }

            return retour;
        }
    }
}