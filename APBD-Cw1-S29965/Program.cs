using APBD_Cw1_S29965.Data;
using APBD_Cw1_S29965.Services.Devices;

var deviceService = new DeviceService();
DataSeeder.SeedDevices(deviceService);
