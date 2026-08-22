using EmployeeApiWithMongoDB.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace EmployeeApiWithMongoDB.Services

{
    public class EmployeeService
    {
        
        private readonly EmployeeDatabaseSettings _settings;
        private readonly IMongoClient _mongoClient;
        private readonly IMongoCollection<Employee> _employeesCollection;

        public EmployeeService(IOptions<EmployeeDatabaseSettings> settings)
        {
            _settings=settings.Value;

            _mongoClient = new MongoClient(
                _settings.ConnectionString);
            var mongoDatabase = _mongoClient.GetDatabase(
                _settings.DatabaseName);
            _employeesCollection = mongoDatabase.GetCollection<Employee>(
                _settings.EmployeesCollectionName);
        }
        public async Task<List<Employee>> GetAsync() =>
            await _employeesCollection.Find(_ => true).ToListAsync();


        public async Task<Employee?> GetAsync(string id) =>
            await _employeesCollection.Find(x => x.Id == id).FirstOrDefaultAsync();


        public async Task CreateAsync (Employee newEmployee) =>
            await _employeesCollection.InsertOneAsync(newEmployee);




        public async Task UpdateAsync(string id, Employee updatedEmployee) =>
            await _employeesCollection.ReplaceOneAsync(x => x.Id == id, updatedEmployee);



        public async Task RemoveAsync(string id) =>
            await _employeesCollection.DeleteOneAsync(x => x.Id == id);
    }
}
