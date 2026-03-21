using APBD_Cw1_S29965.Data;
using APBD_Cw1_S29965.Services.Devices;
using APBD_Cw1_S29965.Services.User;

var deviceService = new DeviceService();
var userService = new UserService();

DataSeeder.SeedDevices(deviceService);
DataSeeder.SeedUsers(userService);
