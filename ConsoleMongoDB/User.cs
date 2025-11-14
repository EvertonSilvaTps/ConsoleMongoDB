// See https://aka.ms/new-console-template for more information

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class User
{
    [BsonId]  // Ele é um objectID
    [BsonRepresentation(BsonType.ObjectId)]  // Representação do tipo objeto ID
    public string Id { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }
    [BsonRepresentation(BsonType.DateTime)]  // Representação do objeto DateTime
    public DateTime CreateAt { get; set; }
    [BsonRepresentation(BsonType.DateTime)]  // Representação do objeto DateTime
    public DateTime UpdateAt { get; set; }
    public bool IsActive { get; set; }

    public User(string login, string password)
    {
        Login = login;
        Password = password;
        CreateAt = DateTime.UtcNow;
        UpdateAt = DateTime.UtcNow;
        IsActive = true;
    }

    public override string? ToString()
    {
        return $"Id: {Id}\nLogin: {Login}\nSenha: {Password}\n" +
            $"Data de Criação: {CreateAt}\n" +
            $"Ultima Atualização: {UpdateAt}\nAtivo: {IsActive}";
    }
}