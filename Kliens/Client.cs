using CarGrpc;
using Grpc.Net.Client;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;

namespace Kliens{
    
    class Client
    {
        public static async Task Main()
        {
            /*
             * 
             TODO:
             0. Check CRUD operations, expand deleting cars so that WHERE will work, and extend all wheres to work for <, >, <=, >=, ~= operations too
         
             */
            AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
            CarGrpc.CarGrpc.CarGrpcClient client = null;

            for (int i = 0; i < 10; i++)
            {
                try
                {
                    var channel = GrpcChannel.ForAddress("http://localhost:5000");
                    client = new CarGrpc.CarGrpc.CarGrpcClient(channel);

                    await client.GetUsersAsync(new GetUsersRequest());

                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Server not ready, retrying... Message: " + ex.Message);
                    await Task.Delay(500);
                }
            }
            List<CarGrpc.User> users = new List<CarGrpc.User>();
            try
            {
               await GetUsers(client, users);
            }catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return;
            }
            string commandstring = "Select an option: \n1.Login\n0.Exit";
            string username, password, role, command;
            Console.WriteLine(commandstring);
            command = Console.ReadLine();
            CarGrpc.User current = new CarGrpc.User();
            while (true)
            {
                if (command == "0" || command.ToLower() == "EXIT".ToLower())
                {
                    Console.WriteLine("Shutting down...");
                    break;
                }
                else if (command == "1" || command.ToLower() == "LOGIN".ToLower())
                {
                    Console.Write("Username: ");
                    username = Console.ReadLine();
                    Console.Write("Passoword: ");
                    password = Console.ReadLine();
                    bool userFound = false;
                    foreach (var user in users)
                    {
                        if (user.Name == username)
                        {
                            if (user.Password == password)
                            {
                                current = new CarGrpc.User();
                                current.Name = user.Name;
                                current.Password = user.Password;
                                current.Role = user.Role;
                                userFound = true;
                                break;
                            }
                        }
                    }
                    if (userFound)
                    {
                        if (current.Role == "admin")
                        {
                            commandstring = "Please select a command:\n1.Add Car\n2.Delete Car\n3.Show Cars\n4.Update Cars\n5.Task 1\n6.Task 2\n7.Task 2 with parameters\n8.Task 3\n9.Show Rentals\n10.Insert Rental\n11.Update Rental\n12.Delete Rental\n\n0.Log out";
                            Console.WriteLine(commandstring);
                            command = Console.ReadLine();
                            while (true)
                            {
                                if (command == "0" || command.ToLower() == "LOGOUT".ToLower())
                                {
                                    Console.WriteLine("Logging out...");
                                    Console.WriteLine("Bye");
                                    current = null;
                                    commandstring = "Select an option: \n1.Login\n0.Exit";
                                    break;
                                }
                                else if ((command == "1" || command.ToLower() == "ADDCAR".ToLower()))
                                {
                                    await AddCar(client);
                                }
                                else if ((command == "2" || command.ToLower() == "DELETECAR".ToLower()))
                                {
                                    await CarDelete(client);
                                }
                                else if (command == "3" || command.ToLower() == "SHOWCARS".ToLower())
                                {
                                    await ShowCars(client);
                                }
                                else if ((command == "4" || command.ToLower() == "UPDATECARS".ToLower()))
                                {
                                    await UpdateCars(client);
                                }
                                else if (command == "5" || command.ToLower() == "TASK01".ToLower())
                                {
                                    await Task01(client);
                                }
                                else if (command == "6" || command.ToLower() == "TASK02".ToLower())
                                {
                                    await Task02(client);
                                }
                                else if (command == "7" || command.ToLower() == "TASK02WP".ToLower())
                                {
                                    await Task02WithParameters(client);
                                }
                                else if (command == "8" || command.ToLower() == "TASK03".ToLower())
                                {
                                    await Task03(client);
                                }
                                else if (command == "9" || command.ToLower() == "SHOWRENTALS".ToLower())
                                {
                                    await ShowRentalsJoined(client);
                                }
                                else if ((command == "10" || command.ToLower() == "INSERTRENTAL".ToLower()))
                                {
                                    await AddRental(client);
                                }
                                else if ((command == "11" || command.ToLower() == "UPDATERENTAL".ToLower()))
                                {
                                    await UpdateRental(client);
                                }
                                else if ((command == "12" || command.ToLower() == "DELETERENTAL".ToLower()))
                                {
                                    await DeleteRentals(client);
                                }
                                else
                                {
                                    Console.WriteLine("Unknown command.");
                                }
                                Console.WriteLine("\n\n" + commandstring);
                                command = Console.ReadLine();
                            }

                        }
                        else
                        {
                            commandstring = "Please select a command:\n1.Show Cars\n2.Task 1\n3.Task 2\n4.Task 2 with parameters\n5.Task 3\n6.Show Rentals\n\n0.Log out";
                            Console.WriteLine(commandstring);
                            command = Console.ReadLine();
                            while (true)
                            {
                                if (command == "0" || command.ToLower() == "LOGOUT".ToLower())
                                {
                                    Console.WriteLine("Logging out...");
                                    Console.WriteLine("Bye");
                                    current = null;
                                    commandstring = "Select an option: \n1.Login\n0.Exit";
                                    break;
                                }
                                else if ((command == "1" || command.ToLower() == "SHOWCARS".ToLower()))
                                {
                                    await ShowCars(client);
                                }
                                else if ((command == "2" || command.ToLower() == "TASK01".ToLower()))
                                {
                                    await Task01(client);
                                }
                                else if (command == "3" || command.ToLower() == "TASK02".ToLower())
                                {
                                    await Task02(client);
                                }
                                else if ((command == "4" || command.ToLower() == "TASK02WP".ToLower()))
                                {
                                    await Task02WithParameters(client);
                                }
                                else if (command == "5" || command.ToLower() == "TASK03".ToLower())
                                {
                                    await Task03(client);
                                }
                                else if (command == "6" || command.ToLower() == "SHOWRENTALS".ToLower())
                                {
                                    await ShowRentalsJoined(client);
                                }
                                else
                                {
                                    Console.WriteLine("Unknown command.");
                                }
                                Console.WriteLine("\n\n" + commandstring);
                                command = Console.ReadLine();
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Username or password incorrect");
                    }
                }
                else if ((command == "13" || command.ToLower() == "REGISTER".ToLower()))
                {
                    Console.WriteLine("\n\nREGISTRATION ");
                    Console.Write("Username: ");
                    username = Console.ReadLine();
                    Console.Write("Password: ");
                    password = Console.ReadLine();
                    role = "user";
                    CarGrpc.User new_user = new CarGrpc.User();
                    new_user.Name = username;
                    new_user.Password = password;
                    new_user.Role = role;

                }
                else
                {
                    Console.WriteLine("Unknown command.");
                }
                Console.WriteLine(commandstring);
                command = Console.ReadLine();

            }
        }  
        public static async Task Register(CarGrpc.CarGrpc.CarGrpcClient client, CarGrpc.User user)
        {
            var request = new RegisterRequest();
            request.User = user;
            try
            {
                RegisterResponse response = await client.RegisterAsync(request);
                Console.WriteLine(response.Message);
            }catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        public static async Task GetUsers(CarGrpc.CarGrpc.CarGrpcClient client, List<CarGrpc.User> into)
        {
            var request = new GetUsersRequest();
            request.UserId = 0;
            request.WhereId = false;
            request.Name = "";
            request.WhereName = false;
            request.Role = "";
            request.WhereRole = false;
            Console.Write("Want to use filters? (y/n) ");
            string temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Want to use filters? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                Console.Write("Want to filter by user.id? (y/n) ");
                string temp2 = Console.ReadLine();
                List<string> operations = new List<string>();
                operations.Add("<");
                operations.Add("<=");
                operations.Add(">=");
                operations.Add(">");
                operations.Add("=");
                operations.Add("~=");
                while (temp2 != "y" && temp2 != "n")
                {
                    Console.Write("Want to filter by user.id? (y/n) ");
                    temp2 = Console.ReadLine();
                }
                if (temp2 == "y")
                {
                    request.WhereId = true;
                    Console.Write("The id should be <, >, <=, >=, ~= or = : ");
                    string temp3 = Console.ReadLine();
                    while (!operations.Contains(temp3))
                    {
                        Console.Write("The id should be <, >, <=, >=, ~= or = : ");
                        temp3 = Console.ReadLine();
                    }
                    Console.Write($"id {temp3} ? = ");
                    request.UserId = int.Parse(Console.ReadLine());
                }
                else if (temp2 == "n")
                {
                    request.WhereId = false;
                }
                Console.Write("Want to filter by user.username? (y/n) ");
                temp2 = Console.ReadLine();
                while (temp2 != "y" && temp2 != "n")
                {
                    Console.Write("Want to filter by user.username? (y/n) ");
                    temp2 = Console.ReadLine();
                }
                if (temp2 == "y")
                {
                    request.WhereName = true;
                    Console.Write("The name should be like: ");
                    string temp3 = Console.ReadLine();
                    while (string.IsNullOrEmpty(temp3))
                    {
                        Console.Write("The name should be like: ");
                        temp3 = Console.ReadLine();
                    }
                    request.Name = temp3;
                }
                else if (temp2 == "n")
                {
                    request.WhereName = false;
                }
                Console.Write("Want to filter by user.role? (y/n) ");
                temp2 = Console.ReadLine();
                while (temp2 != "y" && temp2 != "n")
                {
                    Console.Write("Want to filter by user.role? (y/n) ");
                    temp2 = Console.ReadLine();
                }
                if (temp2 == "y")
                {
                    request.WhereName = true;
                    Console.Write("The role should be like: ");
                    string temp3 = Console.ReadLine();
                    while (string.IsNullOrEmpty(temp3))
                    {
                        Console.Write("The role should be like: ");
                        temp3 = Console.ReadLine();
                    }
                    request.Role = temp3;
                }
                else if (temp2 == "n")
                {
                    request.WhereRole = false;
                }
            }

            try
            {
                var response = await client.GetUsersAsync(request);
                foreach(var user in response.Users)
                {
                    into.Add(user);
                }
                Console.WriteLine(response.Message);
            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public static async Task AddCar(CarGrpc.CarGrpc.CarGrpcClient client)
        {
            var request = new InsertCarRequest();
            Console.Write("(int) CarId = ");
            request.CarId = int.Parse(Console.ReadLine());
            Console.Write("(text) License plate = ");
            request.Licenseplate = Console.ReadLine();
            Console.Write("(text) Drive = ");
            request.Drive = Console.ReadLine();
            Console.Write("(true or false) New car = ");
            request.Newcar = bool.Parse(Console.ReadLine());
            try
            {
                InsertCarResponse response = await client.InsertCarAsync(request);
                Console.WriteLine(response.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"gRPC error: {ex.Message}");
            }
        }
        public static async Task CarDelete(CarGrpc.CarGrpc.CarGrpcClient client)
        {
            var request = new DeleteCarRequest();
            Console.WriteLine("Delete car with (int) id = ");
            request.CarId = int.Parse(Console.ReadLine());
            try
            {
                DeleteCarResponse response = await client.DeleteCarAsync(request);
                Console.WriteLine(response.Message);
            }
            catch(Exception ex)
            {
                Console.WriteLine($"gRPC error: {ex.Message}");
            }
        }
        public static async Task ShowCars(CarGrpc.CarGrpc.CarGrpcClient client)
        {
            var request = new ShowCarRequest();
            Console.Write("Filter by Id?(y/n) ");
            string temp = Console.ReadLine();
            while(temp != "y" && temp != "n")
            {
                Console.Write("Filter by Id?(y/n) ");
                temp = Console.ReadLine();
            }
            if(temp == "y")
            {
                request.WhereId = true;
                Console.Write("The (int) id should be: ");
                request.CarId = int.Parse(Console.ReadLine());
            }
            else if(temp == "n")
            {
                request.WhereId = false;
            }
            Console.Write("Filter by (text) license plate (leave empty if you don't want to filter by license plate): ");
            request.Licenseplate = Console.ReadLine();
            Console.Write("Filter by (text) drive (leave empty if you don't want to filter by drive): ");
            request.Drive = Console.ReadLine();

            Console.Write("Filter by New?(y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Filter by New?(y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.WhereNewcar = true;
                Console.Write("The (true or false) new should be: ");
                string input = Console.ReadLine();
                while(input.ToLower() != "true" && input.ToLower() != "false")
                {
                    Console.Write("The (true or false) new should be: ");
                    input = Console.ReadLine();
                }
                request.Newcar = bool.Parse(input);
            }
            else if (temp == "n")
            {
                request.WhereNewcar = false;
            }

            try
            {
                var response = await client.ShowCarAsync(request);
                if (response.Cars.Count == 0) {
                    Console.WriteLine("Empty set.");
                    Console.WriteLine(response.Message);
                }
                else
                {
                    foreach (var car in response.Cars)
                    {
                        Console.WriteLine($"{car.CarId} - {car.Licenseplate} - {car.Drive} - {car.Newcar}");
                    }
                    Console.WriteLine(response.Message);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("gRPC error: " + ex.Message);
            }
        }
        public static async Task UpdateCars(CarGrpc.CarGrpc.CarGrpcClient client)
        {
            //1. BUILDING THE REQUEST
            var request = new UpdateCarRequest();
            //SET - updating the values of the selected attributes
            request.NumberOfSets = 0;
            //Updating the attribute `id`
            Console.Write("Set new Id?(y/n) ");
            string temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Set new Id?(y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.SetId = true;
                Console.Write("The (int) id should be: ");
                request.NewId = int.Parse(Console.ReadLine());
                request.NumberOfSets += 1;
            }
            else if (temp == "n")
            {
                request.SetId = false;
            }

            //Updating the attribute `licenseplate`
            Console.Write("New (text) licenseplate (leave empty if you don't want to change the license plate): ");
            request.NewLicenseplate = Console.ReadLine();
            if (!string.IsNullOrEmpty(request.NewLicenseplate))
            {
                request.NumberOfSets += 1;
                request.SetNewLicenseplate = true;
            }
        
            //Updating the attribute `drive`
            Console.Write("New (text) drive (leave empty if you don't want to change the drive): ");
            request.NewDrive = Console.ReadLine();
            if (!string.IsNullOrEmpty(request.NewDrive))
            {
                request.NumberOfSets += 1;
                request.SetNewDrive = true;
            }

            //Updating the attribute `new`
            Console.Write("Change the value of the field `new`?(y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Change the value of the field `new`?(y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.SetNewcar = true;
                Console.Write("The (true or false) new should be: ");
                request.ChangeNewcar = bool.Parse(Console.ReadLine());
                request.NumberOfSets += 1;
            }
            else if (temp == "n")
            {
                request.WhereNewcar = false;
            }

            //WHERE - filtering; selecting the rows in which I want to update the values specified before
            request.NumberOfWheres = 0;
            Console.Write("Filter by Id?(y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                //Ensuring the answer is not some random text
                Console.Write("Filter by Id?(y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                //If the user said they want to filter by Id, we ask for the value of the id they want to filter by
                request.WhereId = true;
                Console.Write("The (int) id should be: ");
                request.CarId = int.Parse(Console.ReadLine());
                request.NumberOfWheres += 1;
            }
            else if (temp == "n")
            {
                request.WhereId = false;
            }
            Console.Write("Filter by (text) license plate (leave empty if you don't want to filter by license plate): ");
            request.Licenseplate = Console.ReadLine(); //If left empty, we will not filter by it (handled by server)
            if (!string.IsNullOrEmpty(request.Licenseplate))
            {
                request.NumberOfWheres += 1;
            }
            Console.Write("Filter by (text) drive (leave empty if you don't want to filter by drive): ");
            request.Drive = Console.ReadLine(); //If left empty, we will not filter by it (handled by server)
            if (!string.IsNullOrEmpty(request.Drive))
            {
                request.NumberOfWheres += 1;
            }

            Console.Write("Filter by New?(y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                //Ensuring the answer is not some random text
                Console.Write("Filter by New?(y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                //If the user said they want to filter by `new`, we ask for the value of the `new` they want to filter by
                request.WhereNewcar = true;
                Console.Write("The (true or false) new should be: ");
                request.Newcar = bool.Parse(Console.ReadLine());
                request.NumberOfWheres += 1;
            }
            else if (temp == "n")
            {
                request.WhereNewcar = false;
            }

            //2. HANDLING THE RESPONSE
            try
            {
                var response = await client.UpdateCarAsync(request);
                Console.WriteLine(response.Message);
            }
            catch(Exception ex)
            {
                Console.WriteLine("gRPC error: " + ex.Message);
            }
        }
        public static async Task Task01(CarGrpc.CarGrpc.CarGrpcClient client)
        {
            var request = new ShowCarRequest();
            request.WhereId = false;
            request.Licenseplate = "";
            request.Drive = "electric";
            request.WhereNewcar = true;
            request.Newcar = true;
            try
            {
                var response = await client.ShowCarAsync(request);
                if (response.Cars.Count == 0)
                {
                    Console.WriteLine("Empty set.");
                    Console.WriteLine(response.Message);
                }
                else
                {
                    foreach (var car in response.Cars)
                    {
                        Console.WriteLine($"{car.Licenseplate}");
                    }
                    Console.WriteLine(response.Message);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("gRPC error: " + ex.Message);
            }
        }
        public static async Task Task02(CarGrpc.CarGrpc.CarGrpcClient client) {
            var request = new ShowRentalsOnSpecificDateRequest();
            request.From = "2018-06-20 22:30:00";
            request.To = "2018-06-20 22:30:00";

            try
            {
                var response = await client.Task02Async(request);
                if (response.Plates.Count == 0)
                {
                    Console.WriteLine("Empty set.");
                    Console.WriteLine(response.Message);
                }
                else
                {
                    foreach (var licenseplate in response.Plates)
                    {
                        Console.WriteLine($"{licenseplate}");
                    }
                    Console.WriteLine(response.Message);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"gRPC error: {ex.Message}");
            }
        }
        public static async Task Task02WithParameters(CarGrpc.CarGrpc.CarGrpcClient client)
        {
            var request = new ShowRentalsOnSpecificDateRequest();
            Console.Write("Start of rental (YYYY-MM-DD HH24:MM:SS) = ");
            request.From = Console.ReadLine();
            Console.Write("Time stamp of return (YYYY-MM-DD HH24:MM:SS) = ");
            request.To = Console.ReadLine();
            try
            {
                var response = await client.Task02Async(request);
                if (response.Plates.Count == 0)
                {
                    Console.WriteLine("Empty set.");
                    Console.WriteLine(response.Message);
                }
                else
                {
                    foreach (var licenseplate in response.Plates)
                    {
                        Console.WriteLine($"{licenseplate}");
                    }
                    Console.WriteLine(response.Message);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"gRPC error: {ex.Message}");
            }
        }
        public static async Task Task03(CarGrpc.CarGrpc.CarGrpcClient client)
        {
            var request = new ShowDistancesRequest();
            try
            {
                var response = await client.Task03Async(request);
                if (response.Distances.Count == 0)
                {
                    Console.WriteLine("Empty set.");
                    Console.WriteLine(response.Message);
                }
                else
                {
                    foreach (var DistanceByLicenseplate in response.Distances)
                    {
                        Console.WriteLine($"{DistanceByLicenseplate.Licenseplate} - {DistanceByLicenseplate.Distance}");
                    }
                    Console.WriteLine(response.Message);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"gRPC error: {ex.Message}");
            }
        }

        public static async Task ShowRentalsJoined(CarGrpc.CarGrpc.CarGrpcClient client)
        {
            var request = new ShowRentalRequest();
            request.Join = false;
            request.Groupby = false;
            //SELECT - Here we will specify what we should show in the selection
            Console.Write("Want to show rentals.id? (y/n) ");
            string temp = Console.ReadLine();
            while(temp != "y" && temp != "n")
            {
                Console.Write("Want to show rentals.id? (y/n) ");
                temp = Console.ReadLine();
            }
            if(temp == "y")
            {
                request.ShowId = true;
                request.NumberOfShows += 1;
            }
            else if(temp == "n")
            {
                request.ShowId = false;
            }
            Console.Write("Want to show rentals.carid? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Want to show rentals.carid? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.ShowcarId = true;
                request.NumberOfShows += 1;
            }
            else if (temp == "n")
            {
                request.ShowcarId = false;
            }
            Console.Write("Want to show rentals.rdate? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Want to show rentals.rdate? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.ShowRdate = true;
                request.NumberOfShows += 1;
            }
            else if (temp == "n")
            {
                request.ShowRdate = false;
            }
            Console.Write("Want to show rentals.to? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Want to show rentals.to? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.ShowTo = true;
                request.NumberOfShows += 1;
            }
            else if (temp == "n")
            {
                request.ShowTo = false;
            }
            Console.Write("Want to show rentals.from? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Want to show rentals.from? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.ShowFrom = true;
                request.NumberOfShows += 1;
            }
            else if (temp == "n")
            {
                request.ShowFrom = false;
            }
            Console.Write("Want to show rentals.distance? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Want to show rentals.distance? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.ShowDistance = true;
                request.NumberOfShows += 1;
            }
            else if (temp == "n")
            {
                request.ShowDistance = false;
            }
            //We will show attributes from `cars` only if the user decides to join tables
            Console.Write("Do we want to join? (y/n) ");
            temp = Console.ReadLine();
            if(temp == "y")
            {
                request.Join = true;
                Console.Write("Want to show cars.id? (y/n) ");
                temp = Console.ReadLine();
                while (temp != "y" && temp != "n")
                {
                    Console.Write("Want to show cars.id? (y/n) ");
                    temp = Console.ReadLine();
                }
                if (temp == "y")
                {
                    request.ShowcarscarId = true;
                    request.NumberOfShows += 1;
                }
                else if (temp == "n")
                {
                    request.ShowcarscarId = false;
                }
                Console.Write("Want to show cars.licenseplate? (y/n) ");
                temp = Console.ReadLine();
                while (temp != "y" && temp != "n")
                {
                    Console.Write("Want to show cars.licenseplate? (y/n) ");
                    temp = Console.ReadLine();
                }
                if (temp == "y")
                {
                    request.ShowLicenseplate = true;
                    request.NumberOfShows += 1;
                }
                else if (temp == "n")
                {
                    request.ShowLicenseplate = false;
                }
                Console.Write("Want to show cars.drive? (y/n) ");
                temp = Console.ReadLine();
                while (temp != "y" && temp != "n")
                {
                    Console.Write("Want to show cars.drive? (y/n) ");
                    temp = Console.ReadLine();
                }
                if (temp == "y")
                {
                    request.ShowDrive = true;
                    request.NumberOfShows += 1;
                }
                else if (temp == "n")
                {
                    request.ShowDrive = false;
                }

                Console.Write("Want to show cars.new? (y/n) ");
                temp = Console.ReadLine();
                while (temp != "y" && temp != "n")
                {
                    Console.Write("Want to show cars.new? (y/n) ");
                    temp = Console.ReadLine();
                }
                if (temp == "y")
                {
                    request.ShowNewcar = true;
                    request.NumberOfShows += 1;
                }
                else if (temp == "n")
                {
                    request.ShowNewcar = false;
                }
            }

            //WHERE - Here we will set if we want filters. If yes, we will set all the filters, deciding if we want them one by one, and if for one we say yes,
            //then we will customize the very filter itself. This took me 1 hour to write. I am tired but still in the mood to put easter eggs into the code, so if you found this,
            //Never gonna give you up :p
            Console.Write("Want to use filters? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Want to use filters? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.Where = true;
                Console.Write("Want to filter by rentals.id? (y/n) ");
                string temp2 = Console.ReadLine();
                List<string> operations = new List<string>();
                operations.Add("<");
                operations.Add("<=");
                operations.Add(">=");
                operations.Add(">");
                operations.Add("=");
                operations.Add("~=");
                while (temp2 != "y" && temp2 != "n")
                {
                    Console.Write("Want to filter by rentals.id? (y/n) ");
                    temp2 = Console.ReadLine();
                }
                if (temp2 == "y")
                {
                    request.WhereId = true;
                    Console.Write("The id should be <, >, <=, >=, ~= or = : ");
                    string temp3 = Console.ReadLine();
                    while (!operations.Contains(temp3))
                    {
                        Console.Write("The id should be <, >, <=, >=, ~= or = : ");
                        temp3 = Console.ReadLine();
                    }
                    Console.Write($"id {temp3} ? = ");
                    request.Id = int.Parse(Console.ReadLine());
                }
                else if (temp2 == "n")
                {
                    request.WhereId = false;
                }
                Console.Write("Want to filter by rentals.carid? (y/n) ");
                temp2 = Console.ReadLine();
                while (temp2 != "y" && temp2 != "n")
                {
                    Console.Write("Want to filter by rentals.carid? (y/n) ");
                    temp2 = Console.ReadLine();
                }
                if (temp2 == "y")
                {
                    request.WhereCarId = true;
                    Console.Write("The carid should be <, >, <=, >=, ~= or = : ");
                    string temp3 = Console.ReadLine();
                    while (!operations.Contains(temp3))
                    {
                        Console.Write("The carid should be <, >, <=, >=, ~= or = : ");
                        temp3 = Console.ReadLine();
                    }
                    Console.Write($"Compare id to... (id {temp3} <what?>) = ");
                    request.CarId = int.Parse(Console.ReadLine());
                } 
                else if (temp2 == "n")
                {
                    request.WhereCarId = false;
                }
                Console.Write("Want to filter by rentals.rdate? (y/n) ");
                temp2 = Console.ReadLine();
                while (temp2 != "y" && temp != "n")
                {
                    Console.Write("Want to filter by rentals.rdate? (y/n) ");
                    temp2 = Console.ReadLine();
                }
                if (temp2 == "y")
                {
                    request.WhereRdate = true;
                    while (true)
                    {
                        Console.Write("The date should be (YYYY-MM-DD): ");
                        string input = Console.ReadLine();
                        if (DateTime.TryParse(input, out DateTime dt))
                        {
                            DateTime dtUtc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                            request.Rdate = Timestamp.FromDateTime(dtUtc);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("The date should be (YYYY-MM-DD): ");
                            input = Console.ReadLine();
                        }
                    }
                }
                else if (temp2 == "n")
                {
                    request.WhereRdate = false;
                }
                Console.Write("Want to filter by rentals.from? (y/n) ");
                temp2 = Console.ReadLine();
                while (temp2 != "y" && temp2 != "n")
                {
                    Console.Write("Want to filter by rentals.from? (y/n) ");
                    temp2 = Console.ReadLine();
                }
                if (temp2 == "y")
                {
                    request.WhereFrom = true;
                    while (true)
                    {
                        Console.Write("The date should be (YYYY-MM-DD or YYYY-MM-DD HH24:MM:SS): ");
                        string input = Console.ReadLine();
                        if (DateTime.TryParse(input, out DateTime dt))
                        {
                            DateTime dtUtc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                            request.Rdate = Timestamp.FromDateTime(dtUtc);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("The date should be (YYYY-MM-DD or YYYY-MM-DD HH24:MM:SS): ");
                            input = Console.ReadLine();
                        }
                    }
                }
                else if (temp2 == "n")
                {
                    request.WhereFrom = false;
                }
                Console.Write("Want to filter by rentals.to? (y/n) ");
                temp2 = Console.ReadLine();
                while (temp2 != "y" && temp2 != "n")
                {
                    Console.Write("Want to filter by rentals.to? (y/n) ");
                    temp2 = Console.ReadLine();
                }
                if (temp2 == "y")
                {
                    request.WhereTo = true; 
                    while (true)
                    {
                        Console.Write("The date should be (YYYY-MM-DD or YYYY-MM-DD HH24:MM:SS): ");
                        string input = Console.ReadLine();
                        if (DateTime.TryParse(input, out DateTime dt))
                        {
                            DateTime dtUtc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                            request.Rdate = Timestamp.FromDateTime(dtUtc);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("The date should be (YYYY-MM-DD or YYYY-MM-DD HH24:MM:SS): ");
                            input = Console.ReadLine();
                        }
                    }
                }
                else if (temp2 == "n")
                {
                    request.WhereTo = false;
                }
                Console.Write("Want to filter by rentals.distance? (y/n) ");
                temp2 = Console.ReadLine();
                while (temp2 != "y" && temp2 != "n")
                {
                    Console.Write("Want to filter by rentals.distance? (y/n) ");
                    temp2 = Console.ReadLine();
                }
                if (temp2 == "y")
                {
                    request.WhereDistance = true;
                    Console.Write("The distance should be <, >, <=, >=, ~= or =: ");
                    string temp3 = Console.ReadLine();
                    while (!operations.Contains(temp3))
                    {
                        Console.Write("The distance should be <, >, <=, >=, ~= or =: ");
                        temp3 = Console.ReadLine();
                    }
                    Console.Write($"Compare distance to... (distance {temp3} <what?>) = ");
                    request.Distance = double.Parse(Console.ReadLine());
                }
                else if (temp2 == "n")
                {
                    request.WhereDistance = false;
                }
                //If the user decided to not join, then it is nonsense to filter by the fields from `cars`
                if (request.Join)
                {

                    Console.Write("Want to filter by cars.licenseplate? (y/n) ");
                    temp2 = Console.ReadLine();
                    while (temp2 != "y" && temp2 != "n")
                    {
                        Console.Write("Want to filter by cars.licenseplate? (y/n) ");
                        temp2 = Console.ReadLine();
                    }
                    if (temp2 == "y")
                    {
                        request.WhereLicenseplate = true;
                        Console.Write("The license plate should be: ");
                        request.Licenseplate = Console.ReadLine();
                    }
                    else if (temp2 == "n")
                    {
                        request.WhereLicenseplate = false;
                    }
                    Console.Write("Want to filter by cars.drive? (y/n) ");
                    temp2 = Console.ReadLine();
                    while (temp2 != "y" && temp2 != "n")
                    {
                        Console.Write("Want to filter by cars.drive? (y/n) ");
                        temp2 = Console.ReadLine();
                    }
                    if (temp2 == "y")
                    {
                        request.WhereDrive = true;
                        Console.Write("The drive should be: ");
                        request.Drive = Console.ReadLine();
                    }
                    else if (temp2 == "n")
                    {
                        request.WhereDrive = false;
                    }
                    Console.Write("Want to filter by cars.new? (y/n) ");
                    temp2 = Console.ReadLine();
                    while (temp2 != "y" && temp2 != "n")
                    {
                        Console.Write("Want to filter by cars.new? (y/n) ");
                        temp2 = Console.ReadLine();
                    }
                    if (temp2 == "y")
                    {
                        request.WhereNewcar = true;
                        Console.Write("The car should be new? (true/false): ");
                        request.Newcar = bool.Parse(Console.ReadLine());
                    }
                    else if (temp2 == "n")
                    {
                        request.WhereNewcar = false;
                    }
                }
            }
            else if (temp == "n")
            {
                request.Where = false;
            }
            Console.Write("Do we want to use group by? (y/n) ");
            temp = Console.ReadLine();
            while(temp != "y" && temp != "n")
            {
                Console.Write("Do we want to use group by? (y/n) ");
                temp = Console.ReadLine();
            }
            if(temp == "y")
            {
                request.Groupby = true;
                Console.Write("Type in the grouping by directive: ");
                request.Groupbystring = Console.ReadLine();
            }
            else if(temp == "n")
            {
                request.Groupby = false;
            }

            Console.Write("Do we want to use order by? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Do we want to use order by? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.Orderby = true;
                Console.Write("Type in the order by directive (after each attribute, type in DESC if you want the program to sort it into a descending order, like field1, field2 DESC, field3):\n>");
                request.Orderbystring = Console.ReadLine();
            }
            else if (temp == "n")
            {
                request.Orderby = false;
            }
            //Here, we will get the response
            try
            {
                var response = await client.ShowRentalsJoinedAsync(request); 
                if (response.Rentallist.Count == 0)
                {
                    Console.WriteLine("Empty set.");
                    Console.WriteLine(response.Message);
                }
                else
                {
                    foreach (var DistanceByLicenseplate in response.Rentallist)
                    {
                        List<string> attributes = new List<string>();
                        if (request.ShowId) //rentals.id
                        {
                            attributes.Add(DistanceByLicenseplate.Id.ToString());
                        }
                        if (request.ShowcarId) //rentals.carid
                        {
                            attributes.Add(DistanceByLicenseplate.CarId.ToString());
                        }
                        if (request.ShowRdate)
                        {
                            attributes.Add(DistanceByLicenseplate.Rdate.ToDateTime().ToString("yyyy-MM-dd"));
                        }
                        if (request.ShowFrom)
                        {
                            attributes.Add(DistanceByLicenseplate.From.ToDateTime().ToString("yyyy-MM-dd HH:mm:ss"));
                        }
                        if (request.ShowTo)
                        {
                            attributes.Add(DistanceByLicenseplate.To.ToDateTime().ToString("yyyy-MM-dd HH:mm:ss"));
                        }
                        if (request.ShowDistance)
                        {
                            attributes.Add(DistanceByLicenseplate.Distance.ToString());
                        }
                        if (request.ShowcarscarId)
                        {
                            attributes.Add(DistanceByLicenseplate.CarId.ToString()); //Since it is joined, rentals.carid is same as cars.id
                        }
                        if (request.ShowLicenseplate)
                        {
                            attributes.Add(DistanceByLicenseplate.Licenseplate);
                        }
                        if (request.ShowDrive)
                        {
                            attributes.Add(DistanceByLicenseplate.Drive);
                        }
                        if (request.ShowNewcar)
                        {
                            attributes.Add(DistanceByLicenseplate.Newcar.ToString());
                        }
                        string write = "";
                        int j = 0;
                        for(int i = 0; i < attributes.Count; i++)
                        {
                            write += attributes.ElementAt(i);
                            if(i + 1 != attributes.Count)
                            {
                                write += " - ";
                            }
                        }

                        Console.WriteLine(write);
                    }
                    Console.WriteLine(response.Message);
                }

            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
    
        }

        public static async Task AddRental(CarGrpc.CarGrpc.CarGrpcClient client)
        {
            var request = new InsertRentalRequest();
            Console.Write("(int) id = ");
            request.RentalId = int.Parse(Console.ReadLine());
            Console.Write("(int) carid = ");
            request.CarId = int.Parse(Console.ReadLine());
            string input;
            while (true)
            {
                Console.Write("(YYYY-MM-DD) rdate = ");
                input = Console.ReadLine();
                if (DateTime.TryParse(input, out DateTime dt))
                {
                    DateTime dtUtc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                    request.Rdate = Timestamp.FromDateTime(dtUtc);
                    break;
                }
                else
                {
                    Console.WriteLine("(YYYY-MM-DD) rdate = ");
                    input = Console.ReadLine();
                }
            }
            DateTime dtutcto, dtutcfrom;
            while (true)
            {
                Console.Write("(HH:mm:ss) from = ");
                string timeInput = Console.ReadLine();

                string fullInput =
                    request.Rdate.ToDateTime().Date.ToString("yyyy-MM-dd") +
                    " " +
                    timeInput;

                if (DateTime.TryParse(fullInput, out DateTime dt))
                {
                    dtutcfrom = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                    request.From = Timestamp.FromDateTime(dtutcfrom);
                    break;
                }
            }

            while (true)
            {
                Console.Write("(YYYY-MM-DD HH24:mm:ss or HH:mm:ss) to = ");
                string timeInput = Console.ReadLine();

                string fullInput =
                    request.Rdate.ToDateTime().Date.ToString("yyyy-MM-dd") +
                    " " +
                    timeInput;

                if (DateTime.TryParse(fullInput, out DateTime dt))
                {
                    dtutcfrom = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                    request.To = Timestamp.FromDateTime(dtutcfrom);
                    break;
                }
            }

            Console.Write("(double) distance = ");
            request.Distance = double.Parse(Console.ReadLine());
            try
            {
                InsertRentalResponse response = await client.InsertRentalAsync(request);
                Console.WriteLine(response.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"gRPC error: {ex.Message}");
            }
        }
    
        public static async Task UpdateRental(CarGrpc.CarGrpc.CarGrpcClient client)
        {
            var request = new UpdateRentalRequest();
            request.NumberOfSets = 0;

            // ----- SET ----- //

            // Update rental id
            Console.Write("Set new rental id? (y/n) ");
            string temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Set new rental id? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.SetId = true;
                Console.Write("Enter new rental id: ");
                request.NewId = int.Parse(Console.ReadLine());
                request.NumberOfSets += 1;
            }
            else request.SetId = false;

            // Update carid
            Console.Write("Set new car id? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Set new car id? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.SetCarId = true;
                Console.Write("Enter new car id: ");
                request.NewCarId = int.Parse(Console.ReadLine());
                request.NumberOfSets += 1;
            }
            else request.SetCarId = false;

            // Update rdate (DATE)
            Console.Write("Set new rdate? (y/n) ");
            temp = Console.ReadLine();
            while(temp != "y" && temp != "n")
            {
                Console.Write("Set new rdate? (y/n) ");
                temp = Console.ReadLine();
            }
            if(temp == "y")
            {
                request.SetRdate = true;
                string input;
                while (true)
                {
                    Console.Write("(YYYY-MM-DD) new rdate = ");
                    input = Console.ReadLine();
                    if (DateTime.TryParse(input, out DateTime dt))
                    {
                        DateTime dtUtc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                        request.NewRdate = Timestamp.FromDateTime(dtUtc);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("(YYYY-MM-DD) rdate = ");
                        input = Console.ReadLine();
                    }
                }
                request.NumberOfSets += 1;

            }

            // Update from (TIMESTAMP)
            DateTime dtutcfrom, dtutcto;
            Console.Write("Set new from? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Set new from? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.SetFrom = true;
                string input;

                while (true)
                {
                    Console.Write("(HH:mm:ss) to = ");
                    string timeInput = Console.ReadLine();

                    string fullInput =
                        request.OldRdate.ToDateTime().Date.ToString("yyyy-MM-dd") +
                        " " +
                        timeInput;

                    if (DateTime.TryParse(fullInput, out DateTime dt))
                    {
                        dtutcfrom = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                        request.NewFrom = Timestamp.FromDateTime(dtutcfrom);
                        break;
                    }
                }
                request.NumberOfSets += 1;

            }
            // Update to (TIMESTAMP)
            Console.Write("Set new to? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Set new to? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.SetTo = true;
                string input;

                while (true)
                {
                    Console.Write("(YYYY-MM-DD HH:mm:ss) to = ");
                    input = Console.ReadLine();

                    if (DateTime.TryParse(input, out DateTime dt))
                    {
                        dtutcfrom = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                        request.NewTo = Timestamp.FromDateTime(dtutcfrom);
                        break;
                    }
                }
                request.NumberOfSets += 1;

            }

            // Update distance
            Console.Write("Set new distance? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Set new distance? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.SetDistance = true;
                Console.Write("Enter new distance: ");
                request.NewDistance = double.Parse(Console.ReadLine());
                request.NumberOfSets += 1;
            }
            else request.SetDistance = false;

            // ----- WHERE ----- //
            request.NumberOfWheres = 0;
            Console.Write("Filter by rental id? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Filter by rental id? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.WhereId = true;
                Console.Write("Enter rental id to filter by: ");
                request.OldId = int.Parse(Console.ReadLine());
                request.NumberOfWheres += 1;
            }
            else request.WhereId = false;

            Console.Write("Filter by car id? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Filter by car id? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.WhereCarId = true;
                Console.Write("Enter car id to filter by: ");
                request.OldCarId = int.Parse(Console.ReadLine());
                request.NumberOfWheres += 1;
            }
            else request.WhereCarId = false;

            Console.Write("Want to filter by rentals.rdate? (y/n) ");
            string temp2 = Console.ReadLine();
            while (temp2 != "y" && temp != "n")
            {
                Console.Write("Want to filter by rentals.rdate? (y/n) ");
                temp2 = Console.ReadLine();
            }
            if (temp2 == "y")
            {
                request.WhereRdate = true;
                while (true)
                {
                    Console.Write("The date should be (YYYY-MM-DD): ");
                    string input = Console.ReadLine();
                    if (DateTime.TryParse(input, out DateTime dt))
                    {
                        DateTime dtUtc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                        request.OldRdate = Timestamp.FromDateTime(dtUtc);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("The date should be (YYYY-MM-DD): ");
                        input = Console.ReadLine();
                    }
                }
            }
            else if (temp2 == "n")
            {
                request.WhereRdate = false;
            }
            Console.Write("Want to filter by rentals.from? (y/n) ");
            temp2 = Console.ReadLine();
            while (temp2 != "y" && temp2 != "n")
            {
                Console.Write("Want to filter by rentals.from? (y/n) ");
                temp2 = Console.ReadLine();
            }
            if (temp2 == "y")
            {
                request.WhereFrom = true;
                while (true)
                {
                    Console.Write("The date should be (YYYY-MM-DD or YYYY-MM-DD HH24:MM:SS): ");
                    string input = Console.ReadLine();
                    if (DateTime.TryParse(input, out DateTime dt))
                    {
                        DateTime dtUtc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                        request.OldFrom = Timestamp.FromDateTime(dtUtc);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("The date should be (YYYY-MM-DD or YYYY-MM-DD HH24:MM:SS): ");
                        input = Console.ReadLine();
                    }
                }
            }
            else if (temp2 == "n")
            {
                request.WhereFrom = false;
            }
            Console.Write("Want to filter by rentals.to? (y/n) ");
            temp2 = Console.ReadLine();
            while (temp2 != "y" && temp2 != "n")
            {
                Console.Write("Want to filter by rentals.to? (y/n) ");
                temp2 = Console.ReadLine();
            }
            if (temp2 == "y")
            {
                request.WhereTo = true;
                while (true)
                {
                    Console.Write("The date should be (YYYY-MM-DD or YYYY-MM-DD HH24:MM:SS): ");
                    string input = Console.ReadLine();
                    if (DateTime.TryParse(input, out DateTime dt))
                    {
                        DateTime dtUtc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                        request.OldTo = Timestamp.FromDateTime(dtUtc);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("The date should be (YYYY-MM-DD or YYYY-MM-DD HH24:MM:SS): ");
                        input = Console.ReadLine();
                    }
                }
            }
            else if (temp2 == "n")
            {
                request.WhereTo = false;
            }
            Console.Write("Filter by distance? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Filter by distance? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.WhereDistance = true;
                Console.Write("Enter distance to filter by: ");
                request.OldDistance = double.Parse(Console.ReadLine());
                request.NumberOfWheres += 1;
            }
            else request.WhereDistance = false;

            // ----- SEND REQUEST ----- //
            try
            {
                var response = await client.UpdateRentalAsync(request);
                Console.WriteLine(response.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("gRPC error: " + ex.Message);
            }
        }

        public static async Task DeleteRentals(CarGrpc.CarGrpc.CarGrpcClient client)
        {
            var request = new DeleteRentalsRequest();
            Console.Write("Filter by rental id? (y/n) ");
            string temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Filter by rental id? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.WhereId = true;
                Console.Write("Enter rental id to filter by: ");
                request.Id = int.Parse(Console.ReadLine());
                request.NumberOfWheres += 1;
            }
            else request.WhereId = false;

            Console.Write("Filter by car id? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Filter by car id? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.WhereCarId = true;
                Console.Write("Enter car id to filter by: ");
                request.Carid = int.Parse(Console.ReadLine());
                request.NumberOfWheres += 1;
            }
            else request.WhereCarId = false;

            Console.Write("Want to filter by rentals.rdate? (y/n) ");
            string temp2 = Console.ReadLine();
            while (temp2 != "y" && temp != "n")
            {
                Console.Write("Want to filter by rentals.rdate? (y/n) ");
                temp2 = Console.ReadLine();
            }
            if (temp2 == "y")
            {
                request.WhereRdate = true;
                while (true)
                {
                    Console.Write("The date should be (YYYY-MM-DD): ");
                    string input = Console.ReadLine();
                    if (DateTime.TryParse(input, out DateTime dt))
                    {
                        DateTime dtUtc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                        request.Rdate = Timestamp.FromDateTime(dtUtc);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("The date should be (YYYY-MM-DD): ");
                        input = Console.ReadLine();
                    }
                }
            }
            else if (temp2 == "n")
            {
                request.WhereRdate = false;
            }
            Console.Write("Want to filter by rentals.from? (y/n) ");
            temp2 = Console.ReadLine();
            while (temp2 != "y" && temp2 != "n")
            {
                Console.Write("Want to filter by rentals.from? (y/n) ");
                temp2 = Console.ReadLine();
            }
            if (temp2 == "y")
            {
                request.WhereFrom = true;
                while (true)
                {
                    Console.Write("The date should be (YYYY-MM-DD or YYYY-MM-DD HH24:MM:SS): ");
                    string input = Console.ReadLine();
                    if (DateTime.TryParse(input, out DateTime dt))
                    {
                        DateTime dtUtc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                        request.From = Timestamp.FromDateTime(dtUtc);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("The date should be (YYYY-MM-DD or YYYY-MM-DD HH24:MM:SS): ");
                        input = Console.ReadLine();
                    }
                }
            }
            else if (temp2 == "n")
            {
                request.WhereFrom = false;
            }
            Console.Write("Want to filter by rentals.to? (y/n) ");
            temp2 = Console.ReadLine();
            while (temp2 != "y" && temp2 != "n")
            {
                Console.Write("Want to filter by rentals.to? (y/n) ");
                temp2 = Console.ReadLine();
            }
            if (temp2 == "y")
            {
                request.WhereTo = true;
                while (true)
                {
                    Console.Write("The date should be (YYYY-MM-DD or YYYY-MM-DD HH24:MM:SS): ");
                    string input = Console.ReadLine();
                    if (DateTime.TryParse(input, out DateTime dt))
                    {
                        DateTime dtUtc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                        request.To = Timestamp.FromDateTime(dtUtc);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("The date should be (YYYY-MM-DD or YYYY-MM-DD HH24:MM:SS): ");
                        input = Console.ReadLine();
                    }
                }
            }
            else if (temp2 == "n")
            {
                request.WhereTo = false;
            }
            Console.Write("Filter by distance? (y/n) ");
            temp = Console.ReadLine();
            while (temp != "y" && temp != "n")
            {
                Console.Write("Filter by distance? (y/n) ");
                temp = Console.ReadLine();
            }
            if (temp == "y")
            {
                request.WhereDistance = true;
                Console.Write("Enter distance to filter by: ");
                request.Distance = double.Parse(Console.ReadLine());
                request.NumberOfWheres += 1;
            }
            else request.WhereDistance = false;

            try
            {
                DeleteRentalsResponse response = await client.DeleteRentalsAsync(request);
                Console.WriteLine(response.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"gRPC error: {ex.Message}");
            }
        }
    
    }
}