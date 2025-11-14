using MongoDB.Driver;

var client = new MongoClient("mongodb+srv://evertontps_db_user:2lFSdcBw51P0Wwud@interacaomongo.qrk5kce.mongodb.net/");
//var client = new MongoClient("mongodb://localhost:27017");   // caminho para banco local

var database = client.GetDatabase("ProjAtMongoDB"); // se o banco não existir ele cria

var collection = database.GetCollection<User>("Usuarios");  // se a collection não existir ele cria

//var usuario = new User("Felipe", "123@mudar");       //*Já criado
//collection.InsertOne(usuario);                       //*Já criado

//var usuarioNovos = new List<User>();

//usuarioNovos.Add(new User("Maria", "123mudar"));
//usuarioNovos.Add(new User("João", "123mudar"));
//usuarioNovos.Add(new User("Ana", "123mudar"));

//collection.InsertMany(usuarioNovos);

//var usuarios = collection.Find(x => true).ToList();  // vou buscar tudo da collection e colocar numa lista    | versão síncrona

var usuariosNovos = await collection.FindAsync(x => x.IsActive == true).Result.ToListAsync();  // versão assíncrona

//foreach  (var user in usuarios)   // imprimir a lista
//{
//    Console.WriteLine(user);
//    Console.WriteLine("---");
//}

//var usuario = collection.Find(x => x.Id == "691739de5933aa2844f2dd53").FirstOrDefault();       //  FistOrDefault() = traz a primeira ocorrencia
//var usuario = collection.Find(x => x.Password == "123mudar").ToList();               //  ToList() = traz todas as ocorrencias

//Console.WriteLine(usuario.Count);   // imprimir qtdd de usuarios que foi buscado

//Console.WriteLine(usuario);

// collection.UpdateOne<User>(x => x.Id == "691739de5933aa2844f2dd53", );    // rascunho

//Console.WriteLine("Chegou do Banco assim: \n" + usuario);
//usuario.Password = "456@mudar";  // troca em memoria da classe

//collection.ReplaceOne(x => x.Id == usuario.Id, usuario);   // aqui ele passa meu usuario inteiro, sobrescrevendo com a atualização do Id

collection.UpdateOne(
    x => x.Id == "691739de5933aa2844f2dd53",                          // Filtro
    Builders<User>.Update.Set(y => y.Password, "007@mudar"));         // Atualização

Console.WriteLine(collection.Find(x => x.Id == "691739de5933aa2844f2dd53").FirstOrDefault()); // imprimir de uma busca, com base ao parametro

collection.DeleteOne(x => x.Id == "691739de5933aa2844f2dd53");  // realizar um delete de um objeto