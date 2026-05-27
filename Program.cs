// <copyright file="Program.cs" company="Promotelec Services">
// Copyright (c) Promotelec Services. All rights reserved.
// </copyright>

namespace ExportListeOperationsCertifiees
{
    using ExportListeOperationsCertifiees.DataAccess;
    using ExportListeOperationsCertifiees.Entites;
    using ExportListeOperationsCertifiees.GestionPdfs;
    using Microsoft.Extensions.Configuration;
    using PdfSharp.Fonts;

    /// <summary>
    /// Classe Progrma.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Programme principal.
        /// </summary>
        /// <returns>Rien du tout ?.</returns>
        /// <exception cref="InvalidCastException">ConnectionString incorrecte.</exception>
        public static async Task Main()
        {
            // Configuration de l'appli
            ConfigurationBuilder builder = new();
            builder.AddJsonFile("appsettings.json");
            IConfiguration configuration = builder.Build();

            GlobalFontSettings.FontResolver = new PdfFontResolver();

            try
            {
                Console.Write("Initialisation de l'application... ");
                string? connectionString = configuration.GetConnectionString("SQLServerConnection");
                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new InvalidCastException("ConnectionString SQLServerConnection non trouvée.");
                }

                // On retrouve le mot de passe et on le décrypte
                string? motDePasseCrypte = configuration.GetConnectionString("SQLServerPassword");
                string? motDePasse = string.IsNullOrEmpty(motDePasseCrypte) ? string.Empty : Cryptage.DecryptString(motDePasseCrypte);

                // Maj de la connectionString avec le mot de passe décrypté
                connectionString = connectionString.Replace("[PASSWORD]", motDePasse);
                Console.WriteLine("OK");

                // On retrouve la liste des dossiers
                Console.Write("Récupération de la liste des dossiers... ");
                ApsRepository apsRepository = new(connectionString);
                IEnumerable<Dossier> dossiers = apsRepository.ListeDossiersPourListeOperationsCertifiees();
                Console.WriteLine("OK");

                if (!dossiers.Any())
                {
                    throw new InvalidOperationException("La liste des dossiers à exporter est vide.");
                }

                // On génère le PDF
                Console.Write("Génération du PDF... ");
                byte[] contenuFichierPdf = GenerationPdfListeOperationsCertifiees.GenererPdf(dossiers);
                Console.WriteLine("OK");

                ////// save to temp file
                ////Console.Write("Enregistrement...");
                ////string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".pdf");
                ////await File.WriteAllBytesAsync(path, contenuFichierPdf);
                ////Console.WriteLine("OK");
                ////// open in default PDF application
                ////Console.Write("Ouverture...");
                ////System.Diagnostics.Process process = new()
                ////{
                ////    StartInfo = new System.Diagnostics.ProcessStartInfo(path)
                ////    {
                ////        UseShellExecute = true,
                ////    },
                ////};
                ////process.Start();
                ////Console.WriteLine("OK");
                ////return;

                // Publication vers un répertoire
                string nomFichierPdf = configuration.GetSection("NomFichierPdf").Value ?? string.Empty;
                string cheminRepertoirePublication = configuration.GetSection("CheminRepertoirePublication").Value ?? string.Empty;
                string cheminFichierPdf = Path.Combine(cheminRepertoirePublication, nomFichierPdf);
                if (!string.IsNullOrEmpty(cheminFichierPdf))
                {
                    Console.Write($"Publication vers {cheminRepertoirePublication}... ");
                    ////await File.WriteAllBytesAsync(cheminFichierPdf, contenuFichierPdf);
                    await File.WriteAllBytesAsync(cheminFichierPdf, contenuFichierPdf);

                    Console.WriteLine("OK");
                }
                else
                {
                    Console.WriteLine("Aucune publication n'est paramétrée dans la configuration de l'application.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("Une erreur est survenue : ");
                Console.WriteLine($"{ex.Message}\n{ex.InnerException?.Message}");

                string server = configuration.GetSection("CourrielLog.Smtp").Value ?? string.Empty;
                string emetteur = configuration.GetSection("CourrielLog.Emetteur").Value ?? string.Empty;
                string destinataire = configuration.GetSection("CourrielLog.Destinataire").Value ?? string.Empty;

                if (!string.IsNullOrEmpty(server) && !string.IsNullOrEmpty(emetteur) && !string.IsNullOrEmpty(destinataire))
                {
                    Console.WriteLine();
                    Console.Write($"Envoi d'un mail à {destinataire}...");

                    System.Net.Mail.SmtpClient client = new(server);
                    System.Net.Mail.MailMessage message = new(emetteur, destinataire)
                    {
                        Subject = "ExportListeOperationsCertifiees : une erreur est survenue.",
                        Body = $"Détail de l'erreur : \n{ex.Message}\n{ex.InnerException?.Message}",
                    };

                    client.Send(message);
                    Console.WriteLine("OK");
                }
            }
        }
    }
}