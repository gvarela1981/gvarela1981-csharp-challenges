static class AssemblyLine
{    
    private static readonly int[] SuccessRatesBySpeed = 
        new[] { 0, 100, 100, 100, 100, 90, 90, 90, 90, 80, 77 };

    private static void ValidateSpeed(int speed)
    {
        if (speed > 10 || speed < 0)            
            throw new ArgumentOutOfRangeException(
                nameof(speed),
                speed,
                "Speed debe estar entre 0 y 10."
            );
    }

    private static int CarsPerHour(int speed)
    {
        return 221 * speed;
    }

    public static double SuccessRate(int speed)
    {
        // Return the success rate estimated for a given speed
        ValidateSpeed(speed);
        
        double successRate  = SuccessRatesBySpeed[speed] / 100.0;
        return successRate ;
    }
    
    public static double ProductionRatePerHour(int speed)
    {
        // Return the success rate estimated for a given speed
        ValidateSpeed(speed);
        
        double ratePerHour  = CarsPerHour(speed) * SuccessRatesBySpeed[speed] / 100.0;
        return ratePerHour ;
    }

    public static int WorkingItemsPerMinute(int speed)
    {
        // Return the amount of working cars prouduced per minute for a given speed
        ValidateSpeed(speed);
        
        int carsPerMinute  = (int)ProductionRatePerHour(speed) / 60;
        return carsPerMinute ;
    }
}