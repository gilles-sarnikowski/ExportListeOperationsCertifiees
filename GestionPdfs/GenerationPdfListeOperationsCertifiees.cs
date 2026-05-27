// <copyright file="GenerationPdfListeOperationsCertifiees.cs" company="Promotelec Services">
// Copyright (c) Promotelec Services. All rights reserved.
// </copyright>

namespace ExportListeOperationsCertifiees.GestionPdfs;

using ExportListeOperationsCertifiees.Entites;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

/// <summary>
/// Classe GenerationPdfListeOperationsCertifiees.
/// </summary>
internal static class GenerationPdfListeOperationsCertifiees
{
    // Police de caractère de base
    private const string BaseFontName = "Helvetica";
    private const int BaseFontSize = 8;

    // Marges
    private const double MarginTop = 10;
    private const double MarginRight = 10;
    private const double MarginBottom = 20;
    private const double MarginLeft = 10;

    // chemins vers les fichiers
    private const string CheminRepertoireImages = "Images";
    private const string NomFichierImageTitre = "imageTitre.jpg";
    private const string NomFichierImageLogoLphn = "logo_lphn.png";
    private const string NomFichierImageLogoL2r = "logo_l2r.png";
    private const string NomFichierImageMaisonVert = "maison_vert.png";
    private const string NomFichierImageBatimentCollectifVert = "batimentCollectif_vert.png";
    private const string NomFichierImageMaisonBleu = "maison_bleu.png";
    private const string NomFichierImageBatimentCollectifBleu = "batimentCollectif_bleu.png";
    private const string NomFichierImageLogoPromotelecServices = "logo_promotelecServices.png";
    private const string NomFichierDernierePage = "dernierePage.pdf";

    // Couleurs
    private static readonly Color CouleurBleu = new(0, 128, 183);
    private static readonly Color CouleurVert = new(0, 187, 75);

    /// <summary>
    /// Génère le fichier PDF.
    /// </summary>
    /// <param name="dossiers">Liste des dossiers.</param>
    /// <returns>Fichier PDF sous forme d'un tableau de bytes.</returns>
    public static byte[] GenererPdf(IEnumerable<Dossier> dossiers)
    {
        Document document = new();
        DefineStyles(document);

        // Page de garde
        Section pageGarde = document.AddSection();
        ConfigurePage(pageGarde, avecFooter: false);
        ComposePageDeGarde(pageGarde);

        // Liste Habitat Neuf (LPHN)
        Section sectionLphn = document.AddSection();
        ConfigurePage(sectionLphn, avecFooter: true);
        ComposeTitre(sectionLphn, true);
        ComposeListe(sectionLphn, dossiers.Where(d => d.TypeOperation == Dossier.TypeOperationLphn), true);

        // Liste Rénovation Responsable (L2R)
        Section sectionL2r = document.AddSection();
        ConfigurePage(sectionL2r, avecFooter: true);
        ComposeTitre(sectionL2r, false);
        ComposeListe(sectionL2r, dossiers.Where(d => d.TypeOperation == Dossier.TypeOperationL2r), false);

        // Rendu PDF MigraDoc
        PdfDocumentRenderer renderer = new()
        {
            Document = document,
        };

        renderer.RenderDocument();

        byte[] pdfPrincipal;
        using (MemoryStream ms = new())
        {
            renderer.PdfDocument.Save(ms);
            pdfPrincipal = ms.ToArray();
        }

        // Fusion avec la dernière page PDF (si elle existe)
        string cheminDernierePage = Path.Combine(CheminRepertoireImages, NomFichierDernierePage);
        if (File.Exists(cheminDernierePage))
        {
            byte[] dernierePage = File.ReadAllBytes(cheminDernierePage);
            pdfPrincipal = FusionnerPdfs(pdfPrincipal, dernierePage);
        }

        return pdfPrincipal;
    }

    /// <summary>
    /// Définir les styles.
    /// </summary>
    /// <param name="document">Document concerné.</param>
    /// <exception cref="KeyNotFoundException">Exception si le sytle "Normal" n'existe pas.</exception>
    private static void DefineStyles(Document document)
    {
        Style? normal = document.Styles["Normal"] ?? throw new KeyNotFoundException("normal is null");
        normal.Font.Name = BaseFontName;
        normal.Font.Size = BaseFontSize;

        Style titre = document.Styles.AddStyle("Titre", "Normal");
        titre.Font.Size = BaseFontSize + 12;
        titre.Font.Bold = true;

        Style gras = document.Styles.AddStyle("Gras", "Normal");
        gras.Font.Size = BaseFontSize;
        gras.Font.Bold = true;

        Style grand = document.Styles.AddStyle("Grand", "Normal");
        grand.Font.Size = BaseFontSize + 6;

        Style petit = document.Styles.AddStyle("Petit", "Normal");
        petit.Font.Size = BaseFontSize - 1;
    }

    /// <summary>
    /// Configurer une page.
    /// </summary>
    /// <param name="section">Section concernée.</param>
    /// <param name="avecFooter">Indique s'il faut ajouter le footer.</param>
    private static void ConfigurePage(Section section, bool avecFooter)
    {
        section.PageSetup.PageFormat = PageFormat.A4;
        section.PageSetup.Orientation = Orientation.Landscape;
        section.PageSetup.TopMargin = Unit.FromMillimeter(MarginTop);
        section.PageSetup.RightMargin = Unit.FromMillimeter(MarginRight);
        section.PageSetup.BottomMargin = Unit.FromMillimeter(MarginBottom);
        section.PageSetup.LeftMargin = Unit.FromMillimeter(MarginLeft);

        if (!avecFooter)
        {
            return;
        }

        section.PageSetup.FooterDistance = Unit.FromMillimeter(5);

        HeaderFooter footer = section.Footers.Primary;

        // Table footer
        Table footerTable = footer.AddTable();
        footerTable.AddColumn(Unit.FromCentimeter(8));
        footerTable.AddColumn(Unit.FromCentimeter(12));
        footerTable.AddColumn(Unit.FromCentimeter(8));

        //// DEBUG (optionnel)
        //// footerTable.Borders.Visible = true;
        //// footerTable.Borders.Color = Colors.Red;

        Row row = footerTable.AddRow();

        // Gauche : pagination
        Paragraph pLeft = row.Cells[0].AddParagraph();
        pLeft.AddText("Page ");
        pLeft.AddPageField();
        pLeft.AddText(" / ");
        pLeft.AddNumPagesField();
        pLeft.Style = "Petit";
        pLeft.Format.Alignment = ParagraphAlignment.Left;

        // Centre : date
        Paragraph pCenter = row.Cells[1]
            .AddParagraph($"Liste actualisée le {DateTime.Now:dd/MM/yyyy}");
        pCenter.Style = "Petit";
        pCenter.Format.Alignment = ParagraphAlignment.Center;

        // Droite : logo
        Paragraph pRight = row.Cells[2].AddParagraph();
        string logo = Path.Combine(CheminRepertoireImages, NomFichierImageLogoPromotelecServices);

        if (File.Exists(logo))
        {
            Image img = pRight.AddImage(logo);
            img.Width = Unit.FromCentimeter(3.0);
        }

        pRight.Format.Alignment = ParagraphAlignment.Right;

        foreach (Cell c in row.Cells.OfType<Cell>())
        {
            c.VerticalAlignment = VerticalAlignment.Center;
        }
    }

    /// <summary>
    /// Ajoute la page de garde.
    /// </summary>
    /// <param name="section">Section où ajouter la page de garde.</param>
    private static void ComposePageDeGarde(Section section)
    {
        // Page plein format
        section.PageSetup.TopMargin = 0;
        section.PageSetup.BottomMargin = 0;
        section.PageSetup.LeftMargin = 0;
        section.PageSetup.RightMargin = 0;

        // Tableau : 3 colonnes
        Table table = section.AddTable();
        table.AddColumn(Unit.FromCentimeter(3));
        table.AddColumn(Unit.FromCentimeter(13.3));
        table.AddColumn(Unit.FromCentimeter(13.3));

        ////// DEBUG
        ////table.Borders.Visible = true;
        ////table.Borders.Width = 0.5;
        ////table.Borders.Color = Colors.Red;

        // Lignes du tableau
        Row row1 = table.AddRow();
        Row row2 = table.AddRow();
        Row row3 = table.AddRow();
        Row row4 = table.AddRow();
        Row row5 = table.AddRow();

        // Hauteurs des lignes
        row1.Height = Unit.FromCentimeter(3);
        row2.Height = Unit.FromCentimeter(1);
        row3.Height = Unit.FromCentimeter(6.5);
        row4.Height = Unit.FromCentimeter(1);
        row5.Height = Unit.FromCentimeter(10);

        // Frise orange sur toute la hauteur
        row1.Cells[0].MergeDown = 4;
        row1.Cells[0].Shading.Color = new Color(199, 84, 33);

        // Logo Promotelec
        string logoPromotelec = Path.Combine(CheminRepertoireImages, NomFichierImageLogoPromotelecServices);
        if (File.Exists(logoPromotelec))
        {
            Paragraph pLogo = row1.Cells[2].AddParagraph();
            pLogo.Format.SpaceBefore = Unit.FromMillimeter(5);
            Image imgLogo = pLogo.AddImage(logoPromotelec);
            imgLogo.Width = Unit.FromCentimeter(5);
            pLogo.Format.Alignment = ParagraphAlignment.Right;
        }

        // Titre
        row2.Cells[1].MergeRight = 1;
        Paragraph pTitre = row2.Cells[1].AddParagraph("Liste des opérations certifiées");
        pTitre.Style = "Titre";
        pTitre.Format.Alignment = ParagraphAlignment.Center;

        // Logo Habitat Neuf
        Paragraph pImg = row3.Cells[1].AddParagraph();
        Image img = pImg.AddImage(Path.Combine(CheminRepertoireImages, NomFichierImageLogoLphn));
        img.Width = Unit.FromCentimeter(3);
        pImg.Format.Alignment = ParagraphAlignment.Center;

        // Texte sous le logo Habitat Neuf
        Paragraph pTxt = row3.Cells[1].AddParagraph("HABITAT NEUF");
        pTxt.Style = "Grand";
        pTxt.Format.Alignment = ParagraphAlignment.Center;
        pTxt.Format.SpaceBefore = Unit.FromMillimeter(2);

        // Logo Rénovation Responsable
        pImg = row3.Cells[2].AddParagraph();
        img = pImg.AddImage(Path.Combine(CheminRepertoireImages, NomFichierImageLogoL2r));
        img.Width = Unit.FromCentimeter(3);
        pImg.Format.Alignment = ParagraphAlignment.Center;

        // Texte sous le logo Rénovation Responsable
        pTxt = row3.Cells[2].AddParagraph("RÉNOVATION\nRESPONSABLE");
        pTxt.Style = "Grand";
        pTxt.Format.Alignment = ParagraphAlignment.Center;
        pTxt.Format.SpaceBefore = Unit.FromMillimeter(2);

        // Date d'actualisation de la liste
        row4.Cells[1].MergeRight = 1;
        Paragraph pDate = row4.Cells[1].AddParagraph($"Liste actualisée le {DateTime.Now:dd/MM/yyyy}");
        pDate.Style = "Grand";
        pDate.Format.Alignment = ParagraphAlignment.Left;

        // Image en bas de page
        row5.Cells[1].MergeRight = 1;
        string cheminImageTitre = Path.Combine(CheminRepertoireImages, NomFichierImageTitre);
        if (File.Exists(cheminImageTitre))
        {
            Paragraph pImgTitre = row5.Cells[1].AddParagraph();
            Image imgTitre = pImgTitre.AddImage(cheminImageTitre);
            imgTitre.Width = Unit.FromCentimeter(26);
            pImgTitre.Format.Alignment = ParagraphAlignment.Center;
        }
    }

    /// <summary>
    /// Ajoute le titre d'une section.
    /// </summary>
    /// <param name="section">Section dans laquelle ajouter le titre.</param>
    /// <param name="estNeuf">Indique si on est en neuf (ou en rénovation).</param>
    private static void ComposeTitre(Section section, bool estNeuf)
    {
        Table table = section.AddTable();
        table.AddColumn(Unit.FromCentimeter(3));
        table.AddColumn(Unit.FromCentimeter(25));

        //// DEBUG
        ////table.Borders.Visible = true;
        ////table.Borders.Width = 0.5;
        ////table.Borders.Color = Colors.Red;

        Row row = table.AddRow();

        string logo = Path.Combine(
            CheminRepertoireImages,
            estNeuf ? NomFichierImageLogoLphn : NomFichierImageLogoL2r);

        if (File.Exists(logo))
        {
            row.Cells[0].AddImage(logo).Width = Unit.FromCentimeter(2.5);
        }

        row.Cells[1].Shading.Color = estNeuf ? CouleurBleu : CouleurVert;
        row.Cells[1].VerticalAlignment = VerticalAlignment.Center;

        Paragraph p = row.Cells[1].AddParagraph($"Opérations certifiées Promotelec {(estNeuf ? "Habitat Neuf" : "Rénovation Responsable")}");
        p.Style = "Titre";
        p.Format.Font.Color = Colors.White;
        p.Format.LeftIndent = Unit.FromMillimeter(5);

        Paragraph spacer = section.AddParagraph();
        spacer.Format.SpaceAfter = Unit.FromMillimeter(5);
    }

    /// <summary>
    /// Génère le contenu d'une section (sous forme d'un tableau).
    /// </summary>
    /// <param name="section">Section dans laquelle ajouter le tableau.</param>
    /// <param name="dossiers">Liste des dossiers à afficher.</param>
    /// <param name="estNeuf">Indique si on est en neuf (ou en rénovation).</param>
    private static void ComposeListe(Section section, IEnumerable<Dossier> dossiers, bool estNeuf)
    {
        Table table = section.AddTable();
        table.AddColumn(Unit.FromCentimeter(2));
        table.AddColumn(Unit.FromCentimeter(9));
        table.AddColumn(Unit.FromCentimeter(11));
        table.AddColumn(Unit.FromCentimeter(6));

        //// DEBUG
        ////table.Borders.Visible = true;
        ////table.Borders.Width = 0.5;
        ////table.Borders.Color = Colors.Red;

        Color couleur = estNeuf ? CouleurBleu : CouleurVert;

        AddHeader(table, couleur, "Type", "Opération", "Certification", "Maître d'ouvrage");

        foreach (Dossier dossier in dossiers)
        {
            Row row = table.AddRow();
            row.Height = Unit.FromCentimeter(1.5);
            row.HeightRule = RowHeightRule.AtLeast;

            // On retrouve le bon picto et on génère le bon libellé
            string pictoTypeBatiment;
            string libelleNombreLogements;
            string marquePlurielBatiment = dossier.NombreBatiments > 1 ? "s" : string.Empty;
            string marquePlurielLogement = dossier.NombreLogements > 1 ? "s" : string.Empty;

            if (dossier.TypologieBatiment == "Lotissement de maisons")
            {
                pictoTypeBatiment = estNeuf ? NomFichierImageMaisonBleu : NomFichierImageMaisonVert;
                libelleNombreLogements = $"{dossier.NombreLogements} logement{marquePlurielLogement} individuel{marquePlurielLogement}";
            }
            else
            {
                pictoTypeBatiment = estNeuf ? NomFichierImageBatimentCollectifBleu : NomFichierImageBatimentCollectifVert;
                libelleNombreLogements = $"{dossier.NombreBatiments} bâtiment{marquePlurielBatiment} collectif{marquePlurielBatiment} ({dossier.NombreLogements} logement{marquePlurielLogement})";
            }

            // Picto maison / collectif
            string cheminPicto = Path.Combine(CheminRepertoireImages, pictoTypeBatiment);
            if (File.Exists(cheminPicto))
            {
                Paragraph pPicto = row.Cells[0].AddParagraph();
                Image img = pPicto.AddImage(cheminPicto);
                img.Width = Unit.FromCentimeter(1);
                pPicto.Format.Alignment = ParagraphAlignment.Center;
                row.Cells[0].VerticalAlignment = VerticalAlignment.Center;
            }

            // Opération
            Paragraph p = row.Cells[1].AddParagraph(
                $"{dossier.NomOperation} ({dossier.IdentifiantAPS})\n" +
                $"{libelleNombreLogements}\n" +
                $"à {dossier.CodePostalOperation} {dossier.VilleOperation}");
            p.Format.SpaceBefore = Unit.FromMillimeter(2);

            // Certification
            string marquePlurielOptions = dossier.Options.Split(", ").Length > 1 ? "s" : string.Empty;
            p = row.Cells[2].AddParagraph(
                $"Certifié selon le référentiel {dossier.VersionReferentielLabel}\n" +
                (!string.IsNullOrEmpty(dossier.NiveauAtteint) ? dossier.NiveauAtteint + "\n" : string.Empty) +
                (!string.IsNullOrEmpty(dossier.Options) ? $"Option{marquePlurielOptions} : {dossier.Options.Replace(", ", "\r\n")}" : string.Empty));
            p.Format.SpaceBefore = Unit.FromMillimeter(2);

            // Maître d'ouvrage
            p = row.Cells[3].AddParagraph($"{dossier.NomClient}\n{dossier.CodePostalClient} {dossier.VilleClient}");
            p.Format.SpaceBefore = Unit.FromMillimeter(2);

            // Bordure basse
            foreach (Cell c in row.Cells.OfType<Cell>())
            {
                c.Borders.Bottom.Width = 0.5;
                c.Borders.Bottom.Color = couleur;
            }
        }
    }

    /// <summary>
    /// Ajouter l'entête du tableau.
    /// </summary>
    /// <param name="table">Tableau auquel ajouter l'entête.</param>
    /// <param name="couleur">Couleur à utiliser.</param>
    /// <param name="titres">Liste des  titres.</param>
    private static void AddHeader(Table table, Color couleur, params string[] titres)
    {
        Row row = table.AddRow();
        row.HeadingFormat = true;

        for (int i = 0; i < titres.Length; i++)
        {
            Paragraph p = row.Cells[i].AddParagraph(titres[i]);
            p.Style = "Gras";
            p.Format.Alignment = ParagraphAlignment.Center;
            row.Cells[i].Borders.Bottom.Width = 1;
            row.Cells[i].Borders.Bottom.Color = couleur;
        }
    }

    /// <summary>
    /// Fusionne plusieurs PDf en un seul.
    /// </summary>
    /// <param name="pdfs">Liste des PDf à fusionner (chaque PDf = un tableau de bytes).</param>
    /// <returns>Le PDF fusionné, sous forme d'un tableau de bytes.</returns>
    private static byte[] FusionnerPdfs(params byte[][] pdfs)
    {
        using PdfDocument output = new();

        foreach (byte[] pdf in pdfs.Where(p => p != null))
        {
            using MemoryStream ms = new(pdf);
            using PdfDocument input = PdfReader.Open(ms, PdfDocumentOpenMode.Import);

            foreach (PdfPage page in input.Pages)
            {
                output.AddPage(page);
            }
        }

        using MemoryStream result = new();
        output.Save(result);
        return result.ToArray();
    }
}
