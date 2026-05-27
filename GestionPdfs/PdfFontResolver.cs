// <copyright file="PdfFontResolver.cs" company="Promotelec Services">
// Copyright (c) Promotelec Services. All rights reserved.
// </copyright>

namespace ExportListeOperationsCertifiees.GestionPdfs;

using PdfSharp.Fonts;
using System.IO;

/// <summary>
/// Classe PdfFontResolver.
/// </summary>
public class PdfFontResolver : IFontResolver
{
    /// <summary>
    /// Renvoie une font.
    /// </summary>
    /// <param name="faceName">Nom de la font.</param>
    /// <returns>La font.</returns>
    public byte[] GetFont(string faceName)
    {
        // Police par défaut
        return File.ReadAllBytes(Path.Combine("Fonts", "Helvetica.ttf"));
    }

    /// <summary>
    /// Resolve TypeFacE.
    /// </summary>
    /// <param name="familyName">Nom de la font.</param>
    /// <param name="bold">Est gras ou pas.</param>
    /// <param name="italic">Est italique ou pas.</param>
    /// <returns>Objet FontResolverInfo.</returns>
    public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic)
    {
        // On force TOUT vers la même police
        return new FontResolverInfo("Helvetica");
    }
}