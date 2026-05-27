// <copyright file="Dossier.cs" company="Promotelec Services">
// Copyright (c) Promotelec Services. All rights reserved.
// </copyright>

namespace ExportListeOperationsCertifiees.Entites
{
    /// <summary>
    /// Classe Dossier.
    /// </summary>
    public class Dossier
    {
        /// <summary>
        /// Type d'opération : LPHN.
        /// </summary>
        public static readonly string TypeOperationLphn = "Lphn";

        /// <summary>
        /// Type d'opération : L2R.
        /// </summary>
        public static readonly string TypeOperationL2r = "L2r";

        /// <summary>
        /// Obtient ou définit l'identifiant APS.
        /// </summary>
        public string IdentifiantAPS { get; set; } = string.Empty;

        /// <summary>
        /// Obtient ou définit le nom de l'opération.
        /// </summary>
        public string NomOperation { get; set; } = string.Empty;

        /// <summary>
        /// Obtient ou définit le type d'opération.
        /// </summary>
        public string TypeOperation { get; set; } = string.Empty;

        /// <summary>
        /// Obtient ou définit la typologie du bâtiment.
        /// </summary>
        public string TypologieBatiment { get; set; } = string.Empty;

        /// <summary>
        /// Obtient ou définit le nombre de bâtiments.
        /// </summary>
        public int NombreBatiments { get; set; }

        /// <summary>
        /// Obtient ou définit le nombre de logements.
        /// </summary>
        public int NombreLogements { get; set; }

        /// <summary>
        /// Obtient ou définit le code postal de l'opération.
        /// </summary>
        public string CodePostalOperation { get; set; } = string.Empty;

        /// <summary>
        /// Obtient ou définit la ville de l'opération.
        /// </summary>
        public string VilleOperation { get; set; } = string.Empty;

        /// <summary>
        /// Obtient ou définit la version du référentiel label.
        /// </summary>
        public string VersionReferentielLabel { get; set; } = string.Empty;

        /// <summary>
        /// Obtient ou définit le niveau atteint.
        /// </summary>
        public string NiveauAtteint { get; set; } = string.Empty;

        /// <summary>
        /// Obtient ou définit la liste des options.
        /// </summary>
        public string Options { get; set; } = string.Empty;

        /// <summary>
        /// Obtient ou définit le nom du client.
        /// </summary>
        public string NomClient { get; set; } = string.Empty;

        /// <summary>
        /// Obtient ou définit le code postal du client.
        /// </summary>
        public string CodePostalClient { get; set; } = string.Empty;

        /// <summary>
        /// Obtient ou définit la ville du client.
        /// </summary>
        public string VilleClient { get; set; } = string.Empty;
    }
}