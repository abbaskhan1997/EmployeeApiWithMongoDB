using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;


namespace EmployeeApiWithMongoDB.Models

{
    public class Employee
    {

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
        public string Phone { get; set; }
        public int Salary { get; set; }

        public DateTime CreatedAt { get; set; }

    }
}
