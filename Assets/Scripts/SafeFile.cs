using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public static class SafeFile
{
    private const int EnvelopeVersion = 1;

    [Serializable]
    private class Envelope
    {
        public int version;
        public string checksum;
        public string payload;
    }

    public static bool Write(string path, string payload)
    {
        try
        {
            string temp = path + ".tmp";

            Envelope envelope = new Envelope { version = EnvelopeVersion, payload = payload };
            envelope.checksum = ComputeChecksum(envelope);

            // 1) Primero a un archivo temporal, nunca directo sobre el bueno
            File.WriteAllText(temp, JsonUtility.ToJson(envelope, true), Encoding.UTF8);

            // 2) Se comprueba que se puede leer y es válido
            if (ReadEnvelope(temp) == null)
            {
                Debug.LogError("[SafeFile] El archivo temporal quedó inválido; no se tocó el anterior.");
                File.Delete(temp);
                return false;
            }

            // 3) El archivo anterior (si es válido) pasa a ser la copia de seguridad
            if (File.Exists(path) && ReadEnvelope(path) != null)
                File.Copy(path, path + ".bak", true);

            // 4) Recién ahora se reemplaza
            File.Copy(temp, path, true);
            File.Delete(temp);
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"[SafeFile] No se pudo escribir '{path}': {exception.Message}");
            return false;
        }
    }

    // Devuelve el contenido válido del archivo (o de su copia de seguridad); null si no hay ninguno
    public static string Read(string path)
    {
        Envelope envelope = ReadEnvelope(path);
        if (envelope != null) return envelope.payload;

        envelope = ReadEnvelope(path + ".bak");
        if (envelope != null)
        {
            Debug.LogWarning($"[SafeFile] '{path}' no es válido; se usó la copia de seguridad.");
            return envelope.payload;
        }

        return null;
    }

    public static void Delete(string path)
    {
        foreach (string file in new[] { path, path + ".bak", path + ".tmp" })
        {
            if (File.Exists(file)) File.Delete(file);
        }
    }

    private static Envelope ReadEnvelope(string path)
    {
        try
        {
            if (!File.Exists(path)) return null;

            Envelope envelope = JsonUtility.FromJson<Envelope>(File.ReadAllText(path, Encoding.UTF8));

            if (envelope == null || envelope.payload == null || envelope.version != EnvelopeVersion)
                return null;

            if (envelope.checksum != ComputeChecksum(envelope))
            {
                Debug.LogWarning($"[SafeFile] El checksum de '{path}' no coincide: el archivo está dañado.");
                return null;
            }

            return envelope;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static string ComputeChecksum(Envelope envelope)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(envelope.version + "|" + envelope.payload));
            return Convert.ToBase64String(hash);
        }
    }
}