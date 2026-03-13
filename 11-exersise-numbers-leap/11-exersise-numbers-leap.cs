public static class Leap
{
    public static bool IsLeapYear(int year)
    {
        // year must be divisible by 4
        // if year is divisible by 100 it must also be divisible by 400
        // Examples 
        // 1997 was not a leap year as it's not divisible by 4.
        // 1900 was not a leap year as it's not divisible by 400.
        // 2000 was a leap year!
        return year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
    }
}