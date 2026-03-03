using Rage;
using Stealth.Common.Models;
using Stealth.Common.Natives;
using System;

namespace Stealth.Plugins.Code3Callouts.Models.Vehicles
{

	internal static class VehicleHelper
	{

		internal static VehicleColor GetVehicleColors(Rage.Vehicle v)
		{
			return Stealth.Common.Natives.Vehicles.GetVehicleColors(v);
		}

		internal static void SetVehicleColors(Rage.Vehicle v, int pPrimColor, int pSecColor)
		{
            Stealth.Common.Natives.Vehicles.SetVehicleColors(v,
                new VehicleColor((Stealth.Common.Natives.Vehicles.EPaint)pPrimColor, (Stealth.Common.Natives.Vehicles.EPaint)pSecColor)
                );
		}

        internal static string SetRandomLicensePlate(this Vehicle vehicle)
        {
            string numbers = "0123456789";
            string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            string plate = "";

            // First 2 digits
            for (int i = 0; i < 2; i++)
                plate += numbers[MathHelper.GetRandomInteger(numbers.Length)];

            // Middle 3 letters
            for (int i = 0; i < 3; i++)
                plate += letters[MathHelper.GetRandomInteger(letters.Length)];

            // Last 3 digits
            for (int i = 0; i < 3; i++)
                plate += numbers[MathHelper.GetRandomInteger(numbers.Length)];

            vehicle.LicensePlate = plate;
            return plate;
        }

    }

}