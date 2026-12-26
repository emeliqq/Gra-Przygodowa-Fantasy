
using System.Collections.Generic;

public static class GameState
{
    // Backpack
    public static bool BackpackOpened { get; private set; }

    // Map
    public static bool MapUsed { get; private set; }
    public static bool MapUnlocked { get; private set; }

    // Water choices
    public static bool BottleChosen { get; private set; }
    public static bool HasStoredWater { get; private set; }
    public static bool FilterUsed { get; private set; }

    // Future rewards
    public static bool BonusCardUnlocked { get; private set; }

    // Room lighting
    private static HashSet<string> litRooms = new HashSet<string>();

    // Candle in the cabin
    public static bool CandleLit { get; private set; }

    // Radio and cabin
    public static bool RadioPowered { get; private set; }
    public static bool HasReturnedToCabin { get; private set; }

    // Set to true once the radio room scene exists and calls ReturnToCabin()
    private static readonly bool radioRoomRequired = false;
    public static bool RadioRoomDone => !radioRoomRequired || HasReturnedToCabin;

    public static bool HasSlept { get; private set; }
    public static bool HasExitedCabin { get; private set; }

    // Backpack methods
    public static void OpenBackpack()
    {
        BackpackOpened = true;
    }

    // Map methods
    public static void UseMap()
    {
        MapUsed = true;
        MapUnlocked = true;
    }

    // Water methods
    public static void ChooseBottle()
    {
        BottleChosen = true;
        HasStoredWater = true;
        BonusCardUnlocked = true;
    }

    public static void UseFilter()
    {
        FilterUsed = true;
    }

    // Room lighting methods
    public static bool IsRoomLit(string roomId)
    {
        return litRooms.Contains(roomId);
    }

    public static void LightRoom(string roomId)
    {
        litRooms.Add(roomId);
    }

    // Candle method
    public static void LightCandle()
    {
        CandleLit = true;
    }

    // Radio methods
    public static void PowerRadio()
    {
        RadioPowered = true;
    }

    public static void ReturnToCabin()
    {
        if (!RadioPowered)
            return;

        HasReturnedToCabin = true;
    }

    // Sleep method
    public static void Sleep()
    {
        if (!RadioRoomDone)
            return;

        HasSlept = true;
    }

    // Safe exit method
    public static void ExitCabin()
    {
        if (!RadioRoomDone || !HasSlept)
            return;

        HasExitedCabin = true;
    }

    // Reset all game progress
    public static void ResetGameState()
    {
        BackpackOpened = false;

        MapUsed = false;
        MapUnlocked = false;

        BottleChosen = false;
        HasStoredWater = false;
        FilterUsed = false;

        BonusCardUnlocked = false;

        CandleLit = false;

        RadioPowered = false;
        HasReturnedToCabin = false;
        HasSlept = false;
        HasExitedCabin = false;

        litRooms.Clear();
    }
}
