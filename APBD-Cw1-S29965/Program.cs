using APBD_Cw1_S29965.Data;
using APBD_Cw1_S29965.Demo;
using APBD_Cw1_S29965.Services.Devices;
using APBD_Cw1_S29965.Services.Rental;
using APBD_Cw1_S29965.Services.User;
using APBD_Cw1_S29965.UI;

var deviceService = new DeviceService();
var userService = new UserService();
var rentalService = new RentalService(deviceService);
var ui = new ConsoleUI();

DataSeeder.SeedDevices(deviceService);
DataSeeder.SeedUsers(userService);

var demo = new DemoScenario(ui);
var menu = new Menu(deviceService, userService, rentalService, ui, demo);
menu.Run();
