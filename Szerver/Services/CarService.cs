using Google.Protobuf.WellKnownTypes;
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
    public class CarService : CarGrpc.CarGrpc.CarGrpcBase
    {
        public override async Task<InsertCarResponse> InsertCar(InsertCarRequest request, ServerCallContext context)
        {
            var sql = "INSERT INTO cars (id, licenseplate, drive, new) VALUES (@carId, @licenseplate, @drive, @newcar)";
            try
            {
                var connection = new MySqlConnection(Globals.connectionString);
                var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@carID", request.CarId);
                command.Parameters.AddWithValue("@licenseplate", request.Licenseplate);
                command.Parameters.AddWithValue("@drive", request.Drive);
                command.Parameters.AddWithValue("@newcar", request.Newcar);
                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                connection.Dispose();
                command.Dispose();

                return new InsertCarResponse { Message = "OK" };
            }
            catch (Exception e)
            {
                return new InsertCarResponse
                {
                    Message = "Error inserting car: " + e.Message
                };
            }
        }
        public override async Task<DeleteCarResponse> DeleteCar(DeleteCarRequest request, ServerCallContext context)
        {
            string sql = "DELETE FROM cars WHERE 1 = 1";
            if (request.WhereId)
            {
                sql += " AND id = @id";
            }
            if (!string.IsNullOrEmpty(request.Licenseplate))
            {
                sql += " AND licenseplate LIKE @licenseplate";
            }
            if (!string.IsNullOrEmpty(request.Drive))
            {
                sql += " AND drive LIKE @drive";
            }
            if (request.WhereNewcar)
            {
                sql += " AND new = @newcar";
            }
            try
            {
                var connection = new MySqlConnection(Globals.connectionString);
                var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", request.CarId);
                command.Parameters.AddWithValue("@licenseplate", request.Licenseplate);
                command.Parameters.AddWithValue("@drive", request.Drive);
                command.Parameters.AddWithValue("@newcar", request.Newcar);
                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                connection.Dispose();
                command.Dispose();
                return new DeleteCarResponse
                {
                    Message = $"OK"
                };
            }
            catch (Exception e)
            {
                return new DeleteCarResponse
                {
                    Message = "Error while deleting car: " + e.Message
                };
            }

        }
        public override async Task<ShowCarResponse> ShowCar(ShowCarRequest request, ServerCallContext context)
        {


            string sql = "SELECT * FROM cars WHERE 1=1";
            if (request.WhereId)
            {
                sql += " AND id = @id";
            }
            if (!string.IsNullOrEmpty(request.Licenseplate))
            {
                sql += " AND licenseplate LIKE @licenseplate";
            }
            if (!string.IsNullOrEmpty(request.Drive))
            {
                sql += " AND drive LIKE @drive";
            }
            if (request.WhereNewcar)
            {
                sql += " AND new = @newcar";
            }

            var response = new ShowCarResponse();
            try
            {

                var connection = new MySqlConnection(Globals.connectionString);
                var command = new MySqlCommand(sql, connection);

                if (request.WhereId)
                {
                    command.Parameters.AddWithValue("@id", request.CarId);
                }
                if (!string.IsNullOrEmpty(request.Licenseplate))
                {
                    command.Parameters.AddWithValue("@licenseplate", request.Licenseplate);
                }
                if (!string.IsNullOrEmpty(request.Drive))
                {
                    command.Parameters.AddWithValue("@drive", request.Drive);
                }
                if (request.WhereNewcar)
                {
                    command.Parameters.AddWithValue("@newcar", request.Newcar);
                }
                await connection.OpenAsync();
                var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var car = new CarInfo
                    {
                        CarId = reader.GetInt32("id"),
                        Licenseplate = reader.GetString("licenseplate"),
                        Drive = reader.GetString("drive"),
                        Newcar = reader.GetBoolean("new")
                    };
                    response.Cars.Add(car);
                }
                connection.Dispose();
                command.Dispose();
                response.Message = "OK";
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public override async Task<UpdateCarResponse> UpdateCar(UpdateCarRequest request, ServerCallContext context)
        {

            string sql = "UPDATE cars SET id=id ";
            if (request.SetId)
            {
                sql += ", id = @NewId";
            }
            if (request.SetNewLicenseplate)
            {
                sql += ", licenseplate = @NewLicenseplate";
            }
            if (request.SetNewDrive)
            {
                sql += ", drive = @NewDrive";
            }
            if (request.SetNewcar)
            {
                sql += ", new = @ChangeNewcar";
            }
            if (request.NumberOfWheres != 0)
            {
                sql += " WHERE 1=1 ";
            }
            if (request.WhereId)
            {
                sql += " AND id = @id ";
            }
            if (!string.IsNullOrEmpty(request.Licenseplate))
            {
                sql += " AND licenseplate = @licenseplate";
            }
            if (!string.IsNullOrEmpty(request.Drive))
            {
                sql += " AND drive = @drive";
            }
            if (request.WhereNewcar)
            {
                sql += " AND new = @newcar";
            }

            var response = new UpdateCarResponse();
            try
            {

                var connection = new MySqlConnection(Globals.connectionString);
                var command = new MySqlCommand(sql, connection);

                if (request.SetId)
                {
                    command.Parameters.AddWithValue("@NewId", request.NewId);
                }
                if (request.SetNewLicenseplate)
                {
                    command.Parameters.AddWithValue("@NewLicenseplate", request.NewLicenseplate);
                }
                if (request.SetNewDrive)
                {
                    command.Parameters.AddWithValue("@NewDrive", request.NewDrive);
                }
                if (request.SetNewcar)
                {
                    command.Parameters.AddWithValue("@ChangeNewcar", request.ChangeNewcar);
                }
                if (request.WhereId)
                {
                    command.Parameters.AddWithValue("@id", request.CarId);
                }
                if (!string.IsNullOrEmpty(request.Licenseplate))
                {
                    command.Parameters.AddWithValue("@licenseplate", request.Licenseplate);
                }
                if (!string.IsNullOrEmpty(request.Drive))
                {
                    command.Parameters.AddWithValue("@drive", request.Drive);
                }
                if (request.WhereNewcar)
                {
                    command.Parameters.AddWithValue("@newcar", request.Newcar);
                }
                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                connection.Dispose();
                command.Dispose();
                response.Message = "OK";
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public override async Task<ShowCarResponse> Task01(ShowCarRequest request, ServerCallContext context)
        {
            string sql = "SELECT licenseplate FROM cars WHERE 1=1";
            if (request.WhereId)
            {
                sql += " AND id = @id";
            }
            if (!string.IsNullOrEmpty(request.Licenseplate))
            {
                sql += " AND licenseplate LIKE @licenseplate";
            }
            if (!string.IsNullOrEmpty(request.Drive))
            {
                sql += " AND drive LIKE @drive";
            }
            if (request.WhereNewcar)
            {
                sql += " AND new = @newcar";
            }

            var response = new ShowCarResponse();
            try
            {

                var connection = new MySqlConnection(Globals.connectionString);
                var command = new MySqlCommand(sql, connection);

                if (request.WhereId)
                {
                    command.Parameters.AddWithValue("@id", request.CarId);
                }
                if (!string.IsNullOrEmpty(request.Licenseplate))
                {
                    command.Parameters.AddWithValue("@licenseplate", request.Licenseplate);
                }
                if (!string.IsNullOrEmpty(request.Drive))
                {
                    command.Parameters.AddWithValue("@drive", request.Drive);
                }
                if (request.WhereNewcar)
                {
                    command.Parameters.AddWithValue("@newcar", request.Newcar);
                }
                await connection.OpenAsync();
                var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var car = new CarInfo
                    {
                        CarId = reader.GetInt32("id"),
                        Licenseplate = reader.GetString("licenseplate"),
                        Drive = reader.GetString("drive"),
                        Newcar = reader.GetBoolean("new")
                    };
                    response.Cars.Add(car);
                }
                connection.Dispose();
                command.Dispose();
                response.Message = "OK";
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public override async Task<ShowRentalsOnSpecificDateResponse> Task02(ShowRentalsOnSpecificDateRequest request, ServerCallContext context)
        {
            string sql = "\r\nSELECT DISTINCT c.licenseplate\r\nFROM cars c\r\nJOIN rentals r ON c.id = r.carid\r\nWHERE r.from = @from \r\nOR r.to = @to";
            var response = new ShowRentalsOnSpecificDateResponse();
            try
            {
                var connection = new MySqlConnection(Globals.connectionString);
                var command = new MySqlCommand(sql, connection);

                command.Parameters.AddWithValue("@from", request.From);
                command.Parameters.AddWithValue("@to", request.To);
                await connection.OpenAsync();
                var reader = command.ExecuteReader();
                while (await reader.ReadAsync())
                {
                    var carPlate = new CarLicesnsePlateForTask02
                    {
                        Licenseplate = reader.GetString("licenseplate")
                    };
                    response.Plates.Add(carPlate.Licenseplate);
                }
                connection.Dispose();
                command.Dispose();
                return response;
            }
            catch (Exception ex)
            {
                return new ShowRentalsOnSpecificDateResponse
                {
                    Message = ex.Message
                };
            }
        }
        public override async Task<ShowDistancesResponse> Task03(ShowDistancesRequest request, ServerCallContext context)
        {
            string sql = "SELECT c.licenseplate, SUM(r.distance) AS total_distance\r\nFROM cars c\r\nJOIN rentals r ON c.id = r.carid\r\nGROUP BY c.licenseplate\r\nORDER BY total_distance DESC;";
            var response = new ShowDistancesResponse();
            try
            {
                var connection = new MySqlConnection(Globals.connectionString);
                var command = new MySqlCommand(sql, connection);

                await connection.OpenAsync();
                var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {

                    var distLicense = new DistanceByLicenseplate
                    {
                        Licenseplate = reader.GetString("licenseplate"),
                        Distance = reader.GetDouble("total_distance")
                    };
                    response.Distances.Add(distLicense);
                }

                connection.Dispose();
                command.Dispose();
                return response;
            }
            catch (Exception ex)
            {
                return new ShowDistancesResponse
                {
                    Message = ex.Message
                };
            }
        }
        public override async Task<ShowRentalResponseJoined> ShowRentalsJoined(ShowRentalRequest request, ServerCallContext context)
        {
            string sql = "SELECT ";
            if (request.ShowId) //rentals.id
            {
                sql += " rentals.id";
                if (request.NumberOfShows > 2)
                {
                    sql += ",";
                    request.NumberOfShows -= 1;
                }
            }
            if (request.ShowcarId) //rentals.carid
            {
                sql += " rentals.carid";
                if (request.NumberOfShows > 2)
                {
                    sql += ",";
                    request.NumberOfShows -= 1;
                }
            }
            if (request.ShowRdate)
            {
                sql += " rentals.rdate";
                if (request.NumberOfShows > 2)
                {
                    sql += ",";
                    request.NumberOfShows -= 1;
                }
            }
            if (request.ShowFrom)
            {
                sql += " rentals.`from`";
                if (request.NumberOfShows > 2)
                {
                    sql += ",";
                    request.NumberOfShows -= 1;
                }
            }
            if (request.ShowTo)
            {
                sql += " rentals.`to`";
                if (request.NumberOfShows > 2)
                {
                    sql += ",";
                    request.NumberOfShows -= 1;
                }
            }
            if (request.ShowDistance)
            {
                sql += " rentals.distance";
                if (request.NumberOfShows > 2)
                {
                    sql += ",";
                    request.NumberOfShows -= 1;
                }
            }
            if (request.ShowLicenseplate)
            {
                sql += " cars.licenseplate";
                if (request.NumberOfShows > 2)
                {
                    sql += ",";
                    request.NumberOfShows -= 1;
                }
            }
            if (request.ShowDrive)
            {
                sql += " cars.drive";
                if (request.NumberOfShows > 2)
                {
                    sql += ",";
                    request.NumberOfShows -= 1;
                }
            }
            if (request.ShowNewcar)
            {
                sql += " cars.new";
                if (request.NumberOfShows > 2)
                {
                    sql += ",";
                    request.NumberOfShows -= 1;
                }
            }
            sql += " FROM rentals join cars on rentals.carid = cars.id WHERE 1=1";
            if (request.Where)
            {
                if (request.WhereId)
                {
                    sql += " AND rentals.id = @rentalid"; //rentals.id
                }
                if (request.WhereCarId)
                {
                    sql += " AND rentals.carid = @carid"; //rentals.carid
                }
                if (request.WhereRdate)
                {
                    sql += " AND rentals.rdate = @rdate";
                }
                if (request.WhereFrom)
                {
                    sql += " AND rentals.from = @from";
                }
                if (request.WhereTo)
                {
                    sql += " AND rentals.to = @to";
                }
                if (request.WhereDistance)
                {
                    sql += " AND rentals.distance = @distance";
                }
                if (request.WhereDrive)
                {
                    sql += " AND cars.drive = @drive";
                }
                if (request.WhereLicenseplate)
                {
                    sql += " AND cars.licenseplate LIKE @licenseplate";
                }
                if (request.WhereNewcar)
                {
                    sql += " AND cars.new LIKE @new";
                }
            }
            if (request.Groupby)
            {
                sql += " GROUP BY @groupbystring";
            }
            if (request.Orderby)
            {
                sql += " ORDER BY @orderbystring";
            }
            var connection = new MySqlConnection(Globals.connectionString);
            var command = new MySqlCommand(sql, connection);
            var Response = new ShowRentalResponseJoined();
            try
            {
                if (request.Where)
                {
                    if (request.WhereId)
                    {
                        command.Parameters.AddWithValue("@rentalid", request.Id); //rentals.id
                    }
                    if (request.WhereCarId)
                    {
                        command.Parameters.AddWithValue("@carid", request.CarId); //rentals.carid
                    }
                    if (request.WhereRdate)
                    {
                        command.Parameters.AddWithValue("@rdate", request.Rdate.ToDateTime());
                    }
                    if (request.WhereFrom)
                    {
                        command.Parameters.AddWithValue("@from", request.From.ToDateTime());
                    }
                    if (request.WhereTo)
                    {
                        command.Parameters.AddWithValue("@to", request.To.ToDateTime());
                    }
                    if (request.WhereDistance)
                    {
                        command.Parameters.AddWithValue("@distance", request.Distance);
                    }
                    if (request.WhereDrive)
                    {
                        command.Parameters.AddWithValue("@drive", request.Drive);
                    }
                    if (request.WhereLicenseplate)
                    {
                        command.Parameters.AddWithValue("@licenseplate", request.Licenseplate);
                    }
                    if (request.WhereNewcar)
                    {
                        command.Parameters.AddWithValue("@new", request.Newcar);
                    }
                }
                if (request.Groupby)
                {
                    command.Parameters.AddWithValue("@groupbystring", request.Groupbystring);
                }
                if (request.Orderby)
                {
                    command.Parameters.AddWithValue("@rdate", request.Orderbystring);
                }
                await connection.OpenAsync();
                var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var rentalInfo = new ShowRentalInfo
                    {
                        Id = reader.GetInt32("id"),
                        CarId = reader.GetInt32("carid"),
                        Rdate = Timestamp.FromDateTime(reader.GetDateTime("rdate").ToUniversalTime()),
                        From = Timestamp.FromDateTime(reader.GetDateTime("rdate").ToUniversalTime()),
                        To = Timestamp.FromDateTime(reader.GetDateTime("rdate").ToUniversalTime()),
                        Distance = reader.GetDouble("distance"),
                        CartablecarId = reader.GetInt32("id"),
                        Licenseplate = reader.GetString("licenseplate"),
                        Drive = reader.GetString("drive"),
                        Newcar = reader.GetBoolean("new")
                    };
                    Response.Rentallist.Add(rentalInfo);
                }
                connection.Dispose();
                command.Dispose();
                return Response;

            }
            catch (Exception ex)
            {
                return new ShowRentalResponseJoined
                {
                    Message = ex.Message
                };
            }
        }
        public override async Task<InsertRentalResponse> InsertRental(InsertRentalRequest request, ServerCallContext context)
        {
            string sql = "INSERT INTO rentals (id, carid, rdate, `from`, `to`, distance) VALUES (@id, @carId, @rdate, @from, @to, @distance)";

            try
            {
                var connection = new MySqlConnection(Globals.connectionString);
                var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", request.RentalId);
                command.Parameters.AddWithValue("@carId", request.CarId);
                command.Parameters.AddWithValue("@rdate", request.Rdate.ToDateTime());
                command.Parameters.AddWithValue("@from", request.From.ToDateTime());
                command.Parameters.AddWithValue("@to", request.To.ToDateTime());
                command.Parameters.AddWithValue("@distance", request.Distance);
                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                connection.Dispose();
                command.Dispose();

                return new InsertRentalResponse { Message = "OK" };
            }
            catch (Exception e)
            {
                return new InsertRentalResponse
                {
                    Message = "Error inserting car: " + e.Message
                };
            }
        }

        public override async Task<UpdateRentalResponse> UpdateRental(UpdateRentalRequest request, ServerCallContext context)
        {
            string sql = "UPDATE rentals SET id=id"; // dummy SET to start

            // SET fields
            if (request.SetId) sql += ", id = @NewId";
            if (request.SetCarId) sql += ", carid = @NewCarId";
            if (request.SetRdate) sql += ", rdate = @NewRdate";
            if (request.SetFrom) sql += ", `from` = @NewFrom";
            if (request.SetTo) sql += ", `to` = @NewTo";
            if (request.SetDistance) sql += ", distance = @NewDistance";

            // WHERE filters
            if (request.NumberOfWheres != 0) sql += " WHERE 1=1";
            if (request.WhereId) sql += " AND id = @Id";
            if (request.WhereCarId) sql += " AND carid = @CarId";
            if (request.WhereRdate) sql += " AND rdate = @Rdate";
            if (request.WhereFrom) sql += " AND `from` = @From";
            if (request.WhereTo) sql += " AND `to` = @To";
            if (request.WhereDistance) sql += " AND distance = @Distance";

            var response = new UpdateRentalResponse();

            try
            {
                using var connection = new MySqlConnection(Globals.connectionString);
                using var command = new MySqlCommand(sql, connection);

                // SET parameters
                if (request.SetId) command.Parameters.AddWithValue("@NewId", request.NewId);
                if (request.SetCarId) command.Parameters.AddWithValue("@NewCarId", request.NewCarId);
                if (request.SetRdate) command.Parameters.AddWithValue("@NewRdate", request.NewRdate.ToDateTime());
                if (request.SetFrom) command.Parameters.AddWithValue("@NewFrom", request.NewFrom.ToDateTime());
                if (request.SetTo) command.Parameters.AddWithValue("@NewTo", request.NewTo.ToDateTime());
                if (request.SetDistance) command.Parameters.AddWithValue("@NewDistance", request.NewDistance);

                // WHERE parameters
                if (request.WhereId) command.Parameters.AddWithValue("@Id", request.OldId); // or request.Id if you add it
                if (request.WhereCarId) command.Parameters.AddWithValue("@CarId", request.OldCarId);
                if (request.WhereRdate) command.Parameters.AddWithValue("@Rdate", request.OldRdate.ToDateTime());
                if (request.WhereFrom) command.Parameters.AddWithValue("@From", request.OldFrom.ToDateTime());
                if (request.WhereTo) command.Parameters.AddWithValue("@To", request.OldTo.ToDateTime());
                if (request.WhereDistance) command.Parameters.AddWithValue("@Distance", request.OldDistance);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                response.Message = "OK";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"Error: {ex.Message}";
                return response;
            }
        }
        public override async Task<DeleteRentalsResponse> DeleteRentals(DeleteRentalsRequest request, ServerCallContext context)
        {
            string sql = "DELETE FROM rentals WHERE 1=1";
            if (request.WhereId)
            {
                sql += " AND id = @id";
            }
            if (request.WhereRdate)
            {
                sql += " AND rdate = @rdate";
            }
            if (request.WhereFrom)
            {
                sql += " AND from = @from";
            }
            if (request.WhereTo)
            {
                sql += " AND to = @to";
            }
            if (request.WhereCarId)
            {
                sql += " AND carId = @carId";
            }
            if (request.WhereDistance)
            {
                sql += " AND distance = @distance";
            }

            try
            {

                var connection = new MySqlConnection(Globals.connectionString);
                var command = new MySqlCommand(sql, connection);

                if (request.WhereId)
                {
                    command.Parameters.AddWithValue("@id", request.Id);
                }
                if (request.WhereCarId) command.Parameters.AddWithValue("@carid", request.Carid);
                if (request.WhereRdate) command.Parameters.AddWithValue("@rdate", request.Rdate.ToDateTime());
                if (request.WhereFrom) command.Parameters.AddWithValue("@from", request.From.ToDateTime());
                if (request.WhereTo) command.Parameters.AddWithValue("@to", request.To.ToDateTime());
                if (request.WhereDistance) command.Parameters.AddWithValue("@distance", request.Distance);
                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                connection.Dispose();
                command.Dispose();
                return new DeleteRentalsResponse
                {
                    Message = "OK"
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
