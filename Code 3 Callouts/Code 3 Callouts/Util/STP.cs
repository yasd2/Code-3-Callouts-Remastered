using LSPD_First_Response.Engine.Scripting.Entities;
using LSPD_First_Response.Mod.API;
using Rage;
using Stealth.Plugins.Code3Callouts;
using System;
using System.Security.Cryptography;

namespace Stealth.Plugins.Code3Callouts.Util;

internal static class STP
{
    public static bool IsInstalled { get; } = Common.IsSTPInstalled;

    #region STP Ped Extensions
    // ====> StopThePed <====
    // STP ped stuff
    internal static void isWanted(this Ped ped, bool isWanted = true)
        => isWanted2(ped, isWanted);

    private static void isWanted2(this Ped ped, bool isWanted = true)
    {
        Persona persona = Functions.GetPersonaForPed(ped);
        persona.Wanted = isWanted;

        Functions.SetPersonaForPed(ped, persona);
        // Echoo said STP & LSPDFR isWanted is snychronized ;) Shoutout Echo
    }

    internal static void SoberSTP(this Ped ped)
    {
        if (IsInstalled)
        {
            ped.DrunkSTP2(false);
        }
    }

    internal static void DrunkSTP(this Ped ped)
    {
        if (IsInstalled)
        {
            ped.DrunkSTP2(true);
        }
    }

    private static void DrunkSTP2(this Ped ped, bool drunk = true)
    {
        if (IsInstalled)
        {
            StopThePed.API.Functions.setPedAlcoholOverLimit(ped, drunk);
        }
    }

    internal static void DrugsSTP(this Ped ped, Boolean drugged = true)
    {
        if (IsInstalled)
        {
            ped.DrugsSTP2(drugged);
        }
    }

    private static void DrugsSTP2(this Ped ped, Boolean drugged = true)
    {
        if (IsInstalled)
        {
            StopThePed.API.Functions.setPedUnderDrugsInfluence(ped, drugged);
        }
    }

    internal static void givePedItemsSTP(this Ped ped)
    {
        if (IsInstalled)
        {
            ped.givePedItemsSTP2();
        }

        else if (!IsInstalled)
        {
            int number = MathHelper.GetRandomInteger(1, 7);
            if (number == 1) Functions.AddPedContraband(ped, ContrabandType.Misc, "Rare illegal fish");
            if (number == 2) Functions.AddPedContraband(ped, ContrabandType.Weapon, "Fishing knife");
            if (number == 3) Functions.AddPedContraband(ped, ContrabandType.Contraband, "Beer");
            if (number == 4) Functions.AddPedContraband(ped, ContrabandType.Contraband, "Wine bottle");
            if (number == 5) Functions.AddPedContraband(ped, ContrabandType.Misc, "A copy of gta");
            if (number == 6) Functions.AddPedContraband(ped, ContrabandType.Weapon, "A revolver");
        }
    }

    private static void givePedItemsSTP2(this Ped ped)
    {
        if (IsInstalled)
        {
            StopThePed.API.Functions.injectPedSearchItems(ped);
        }
    }
    #endregion STP Ped Extensions



    #region STP Vehicle Extensions
    // STP vehicle stuff
    internal static void giveVehicleItemsSTP(this Vehicle car)
    {
        if (IsInstalled)
        {
            car.giveVehicleItemsSTP2();
        }
    }

    private static void giveVehicleItemsSTP2(this Vehicle car)
    {
        if (IsInstalled)
        {
            StopThePed.API.Functions.injectVehicleSearchItems(car);
        }
    }

    internal static void ExpiredRegistrationSTP(this Vehicle car)
    {
        if (IsInstalled)
        {
            car.ExpiredRegistrationSTP2();
        }
    }

    private static void ExpiredRegistrationSTP2(this Vehicle car)
    {
        if (IsInstalled)
        {
            StopThePed.API.Functions.setVehicleRegistrationStatus(car, StopThePed.API.STPVehicleStatus.Expired);
        }
    }

    internal static void ExpiredInsuranceSTP(this Vehicle car)
    {
        if (IsInstalled)
        {
            car.ExpiredInsuranceSTP2();
        }
    }

    private static void ExpiredInsuranceSTP2(this Vehicle car)
    {
        if (IsInstalled)
        {
            StopThePed.API.Functions.setVehicleInsuranceStatus(car, StopThePed.API.STPVehicleStatus.Expired);
        }
    }
    #endregion STP Vehicle Extensions
}
