using Grpc.Core;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarGrpc;

namespace Kliens_Szerver_App.Services
{
    public class UserService : CarGrpc.UserGrpc.UserGrpcBase
    {
        public override async Task<RegisterResponse> Register(RegisterRequest request, ServerCallContext context)
        {
            var sql = "INSERT INTO users (username, password, role) VALUES (@username, @password, @role)";
            try
            {
                var connection = new MySqlConnection(Globals.connectionString);
                var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@username", request.User.Name);
                command.Parameters.AddWithValue("@password", request.User.Password);
                command.Parameters.AddWithValue("@role", request.User.Role);
                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                connection.Dispose();
                command.Dispose();

                return new RegisterResponse { Message = "OK" };
            }
            catch (Exception e)
            {
                return new RegisterResponse
                {
                    Message = "Error inserting car: " + e.Message
                };
            }
        }
        public override async Task<GetUsersResponse> GetUsers(GetUsersRequest request, ServerCallContext context)
        {
            string sql = "SELECT * FROM users WHERE 1=1";
            if (request.WhereId)
            {
                sql += " AND id = @id";
            }
            if (!string.IsNullOrEmpty(request.Name))
            {
                sql += " AND username LIKE @name";
            }
            if (!string.IsNullOrEmpty(request.Role))
            {
                sql += " AND role LIKE @role";
            }

            var response = new GetUsersResponse();
            try
            {

                var connection = new MySqlConnection(Globals.connectionString);
                var command = new MySqlCommand(sql, connection);

                if (request.WhereId)
                {
                    command.Parameters.AddWithValue("@id", request.UserId);
                }
                if (!string.IsNullOrEmpty(request.Name))
                {
                    command.Parameters.AddWithValue("@name", "%" + request.Name + "%");
                }
                if (!string.IsNullOrEmpty(request.Role))
                {
                    command.Parameters.AddWithValue("@role", request.Role);
                }
                await connection.OpenAsync();
                var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var user = new CarGrpc.User
                    {
                        Name = reader.GetString("username"),
                        Password = reader.GetString("password"),
                        Role = reader.GetString("role")
                    };
                    response.Users.Add(user);
                }
                connection.Dispose();
                command.Dispose();
                response.Message = "OK";
                return response;
            }
            catch (Exception ex)
            {
                response = new GetUsersResponse();
                response.Message = ex.Message;
                return response;
            }
        }
    }
}
