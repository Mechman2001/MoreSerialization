using UnityEngine;
using System;
using System.Text; //UTF-8 encoding
using System.Security.Cryptography;
using System.IO; //AES

public class Encryption
{
    //private static readonly string key = "1234567890123456"; //AES-128

    private static string keyPath = Path.Combine(Application.persistentDataPath, "encryption.key");

    public static byte[] GetOrCreateKey()
    {
        if (File.Exists(keyPath))
        {
            return File.ReadAllBytes(keyPath);
        }

        byte[] newKey = new byte[32]; //a6, 24, or 32

        using (RandomNumberGenerator tmp = RandomNumberGenerator.Create())
        {
            tmp.GetBytes(newKey);
        }

        File.WriteAllBytes(keyPath, newKey);

        return newKey;
    }

    public static string Encrypt(string text)
    {
        using (Aes aes = Aes.Create())
        {
            //aes.Key = Encoding.UTF8.GetBytes(key);
            aes.Key = GetOrCreateKey();
            aes.GenerateIV();

            ICryptoTransform encrypter = aes.CreateEncryptor();

            byte[] inputBytes = Encoding.UTF8.GetBytes(text);

            byte[] encryptedData = encrypter.TransformFinalBlock(inputBytes, 0, inputBytes.Length);

            return Convert.ToBase64String(aes.IV) + ":" + Convert.ToBase64String(encryptedData);
        }
    }

    public static string Decrypt(string codeText)
    {
        string[] pieces = codeText.Split(':');

        byte[] iv = Convert.FromBase64String(pieces[0]);
        byte[] data = Convert.FromBase64String(pieces[1]);

        using (Aes aes = Aes.Create())
        {
            //aes.Key = Encoding.UTF8.GetBytes(key);
            aes.Key = GetOrCreateKey();
            aes.IV = iv;

            ICryptoTransform decryptor = aes.CreateDecryptor();

            byte[] decrypted = decryptor.TransformFinalBlock(data, 0, data.Length);

            
            return Encoding.UTF8.GetString(decrypted);
        }
    }
}
