using Microsoft.Data.SqlClient;
using Dapper;

public class BD 
{

private readonly string _connectionString =@"Server=localhost;Database=TpDiciembreprog;Integrated Security=True;TrustServerCertificate=True;";

 // ===== PARTE 2a: esta consulta trae TODAS las bicicletas. Cambiala para que traiga solo las disponibles =====
 public List<Bicicleta> ObtenerBicicletas()
 {
   List<Bicicleta> bicicletas = new List<Bicicleta>();
   using (SqlConnection connection = new SqlConnection(_connectionString)) 
   {
    string query = "SELECT * FROM Bicicleta";
    bicicletas = connection.Query<Bicicleta>(query).ToList();
   }
   return bicicletas;
 }

 public void AgregarAlquiler (string NombreCliente, int BicicletaId, int CantidadHoras)

 {
   string query = "INSERT INTO Alquiler (BicicletaId, NombreCliente, CantidadHoras)  VALUES (@BicicletaId, @NombreCliente, @CantidadHoras)";
   using (SqlConnection connection = new SqlConnection(_connectionString)) 
   {
    connection.Execute (query, new {BicicletaId = BicicletaId, NombreCliente = NombreCliente, CantidadHoras = CantidadHoras });
   }

 }

 // Agregado por el profe: trae UNA bicicleta por su Id (o null si no existe)
 public Bicicleta ObtenerBicicleta(int id)
 {
   Bicicleta bicicleta = null;
   using (SqlConnection connection = new SqlConnection(_connectionString)) 
   {
    string query = "SELECT * FROM Bicicleta WHERE Id = @Id";
    bicicleta = connection.QueryFirstOrDefault<Bicicleta>(query, new { Id = id });
   }
   return bicicleta;
 }

 // ===== PARTE 2b: escribir el metodo MarcarNoDisponible(int id) =====
 // Tiene que hacer un UPDATE que ponga Disponible = 0 en la bicicleta con ese Id.


 // ===== OPCIONAL (si te sobra tiempo): escribir el metodo ObtenerAlquileres() =====
 // Tiene que devolver una List<Alquiler> con todos los alquileres de la tabla Alquiler.


}
