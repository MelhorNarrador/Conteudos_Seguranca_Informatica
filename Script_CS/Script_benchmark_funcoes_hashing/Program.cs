/* 
Pacotes NuGet necessarios:
dotnet add package BCrypt.Net-Next
dotnet add package Konscious.Security.Cryptography.Argon2
*/
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Schema;
using BCrypt.Net;
using Konscious.Security.Cryptography;

//Bcypt
int repsBcryptlength = 100;
//Argon
int repsArgonlength = 100;

//MD5
byte[] pw = Encoding.UTF8.GetBytes("Joao123");
int repslength = 1_000_000;
var cronometro = Stopwatch.StartNew();

for (int reps = 0; reps < repslength; reps++)
{
    MD5.HashData(pw);
}

cronometro.Stop();

double segundosMD5 = cronometro.Elapsed.TotalSeconds;
Console.WriteLine($"{repslength / segundosMD5:N0} Hashes MD5 por segundo");

//Bcrypt
BCrypt.Net.BCrypt.HashPassword("WarmUP", 10);
cronometro.Restart();

for (int reps = 0; reps < repsBcryptlength; reps++)
{
    BCrypt.Net.BCrypt.HashPassword("Joao123", 10);
}

cronometro.Stop();

double msegundosBcrypt = cronometro.Elapsed.TotalSeconds;
Console.WriteLine($"{repsBcryptlength / msegundosBcrypt:N0} hashes Bcrypt por segundo");

//Argon2
var argon2 = new Argon2id(pw);
argon2.Salt = RandomNumberGenerator.GetBytes(16);
argon2.MemorySize = 65536; //64MiB
argon2.Iterations = 3;
argon2.DegreeOfParallelism = 4;

argon2.GetBytes(32);
cronometro.Restart();

for (int reps = 0; reps < repsArgonlength; reps++)
{
    argon2.GetBytes(32);
}

cronometro.Stop();

double msegundosArgon = cronometro.Elapsed.TotalSeconds;
Console.WriteLine($"{repsArgonlength / msegundosArgon:N0} hashes Argon2id por segundo");
