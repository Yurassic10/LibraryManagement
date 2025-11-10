using System.Security.Cryptography;
using System.Text;

string password = "yura123";
using var sha256 = SHA256.Create();
var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
string hashBase64 = Convert.ToBase64String(hashBytes);
Console.WriteLine(hashBase64);
