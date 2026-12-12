using BlogAPI.Models.UserModels;
using Dapper;
using Microsoft.Data.SqlClient;

namespace BlogAPI.Data
{
    public class UserRepo : IUserRepo
    {
        private readonly string _connectionString;

        public UserRepo(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<UserGetMany> GetUsers()
        {
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<UserGetMany>("EXEC dbo.User_GetMany");
        }

        public UserGetOne GetUser(string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            return connection.QueryFirstOrDefault<UserGetOne>(
                "EXEC dbo.User_GetOne @UserId = @UserId", new { UserId = userId });
        }

        public UserGetOne NewUser(NewUserRequest user)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute("EXEC dbo.User_Insert @UserId = @UserId, @Name = @Name", user);
            }
            return GetUser(user.UserId);
        }

        public UserGetOne ChangeUser(string userId, ChangeUserRequest user)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(
                    "EXEC dbo.User_Update @UserId = @UserId, @Name = @Name",
                    new { UserId = userId, user.Name });
            }
            return GetUser(userId);
        }

        public void DeleteUser(string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Execute("EXEC dbo.User_Delete @UserId = @UserId", new { UserId = userId });
        }
    }
}
