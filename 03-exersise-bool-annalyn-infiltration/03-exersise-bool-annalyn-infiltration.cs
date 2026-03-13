static class QuestLogic
{
    // Implement rescue logic
    public static bool CanFastAttack(bool knightIsAwake)
    {
        // Returns true if knightIsAwake is false
        try {
            return !knightIsAwake;
        }
        catch {throw new NotImplementedException("Please implement the (static) QuestLogic.CanFastAttack() method");
              }
    }

    public static bool CanSpy(bool knightIsAwake, bool archerIsAwake, bool prisonerIsAwake)
    {
        // Return tru if one of the inputs is true
        try {
            return knightIsAwake || archerIsAwake || prisonerIsAwake ;
        }
        catch {
            throw new NotImplementedException("Please implement the (static) QuestLogic.CanSpy() method");
        }
    }

    public static bool CanSignalPrisoner(bool archerIsAwake, bool prisonerIsAwake)
    {
        // Return true if prisoner is awake and archer is sleeping
        try {
            return (!archerIsAwake && prisonerIsAwake);
        }
        catch {
            throw new NotImplementedException("Please implement the (static) QuestLogic.CanSignalPrisoner() method");
              }
    }

    public static bool CanFreePrisoner(bool knightIsAwake, bool archerIsAwake, bool prisonerIsAwake, bool petDogIsPresent)
    {
        // Return true if petDogIsPresent and archerIsAwake = false or petDogIsPresent = false and prisonerIsAwake and archerIsAwake and knightIsAwake
        try {
            return ((petDogIsPresent && !archerIsAwake) || (!petDogIsPresent && prisonerIsAwake && !knightIsAwake && !archerIsAwake));
        }
        catch {throw new NotImplementedException("Please implement the (static) QuestLogic.CanFreePrisoner() method");
              }
    }
}
