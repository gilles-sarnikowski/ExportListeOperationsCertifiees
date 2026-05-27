// <copyright file="Cryptage.cs" company="Promotelec Services">
// Copyright (c) Promotelec Services. All rights reserved.
// </copyright>

namespace ExportListeOperationsCertifiees
{
    using System.Security.Cryptography;
    using System.Text;

    /// <summary>
    /// Classe Cryptage.
    /// </summary>
    public static class Cryptage
    {
        /// <summary>
        /// Clé utilisée pour le cryptage.
        /// </summary>
        private static readonly string Key = "CLE_DE_CRYPTAGE_A_DEFINIR_ICI";

        /// <summary>
        /// Crypte une chaine de caractères.
        /// </summary>
        /// <param name="text">Chaine à encrypter.</param>
        /// <returns>Chaine cryptée.</returns>
        public static string EncryptString(string text)
        {
            var aes = Aes.Create();
            var encryptor = aes.CreateEncryptor(Encoding.UTF8.GetBytes(Key), aes.IV);

            using var memoryStream = new MemoryStream();
            using var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);
            using (var streamWriter = new StreamWriter(cryptoStream))
            {
                streamWriter.Write(text);
            }

            var iv = aes.IV;
            var encrypted = memoryStream.ToArray();

            return Convert.ToBase64String([.. iv, .. encrypted]);
        }

        /// <summary>
        /// Décrypte une chaine de caractère cryptée.
        /// </summary>
        /// <param name="cipherText">Chaine de caractères cryptée.</param>
        /// <returns>Chaine décryptée.</returns>
        public static string DecryptString(string cipherText)
        {
            var fullCipher = Convert.FromBase64String(cipherText);
            var iv = fullCipher.Take(16).ToArray();
            var cipher = fullCipher.Skip(16).ToArray();

            var aes = Aes.Create();
            var decryptor = aes.CreateDecryptor(Encoding.UTF8.GetBytes(Key), iv);

            using var memoryStream = new MemoryStream(cipher);
            using var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);
            using var streamReader = new StreamReader(cryptoStream);

            return streamReader.ReadToEnd();
        }
    }
}