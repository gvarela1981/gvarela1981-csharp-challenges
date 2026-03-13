public static class PhoneNumber
{
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        // Return phone number analisis
        // IsNewYork true if 212-NNN-NNNN example 212-515-9876
        // IsFake true if the format is not NNN-NNN-NNNN
        // LocalNumber a number of the pattern NNNN
        try {
            var splittedNumber = phoneNumber.Split(new[] {"-"}, 3, StringSplitOptions.None);
            if (splittedNumber.Length != 3)
                throw new FormatException("Formato de numero invalido");
            
            (string areaCode, string firstNumber, string lastNumber) formattedPhoneNumber = (splittedNumber[0], splittedNumber[1], splittedNumber[2]);
            if (formattedPhoneNumber.areaCode.Length > 3 || formattedPhoneNumber.firstNumber.Length > 3 || formattedPhoneNumber.lastNumber.Length > 4)
                throw new FormatException("Formato de numero invalido");
            
            var IsNewYork = formattedPhoneNumber.areaCode == "212" ? true : false;
            var IsFake = formattedPhoneNumber.firstNumber == "555" ? true : false;
            var LocalNumber = formattedPhoneNumber.lastNumber;
            return (IsNewYork, IsFake, LocalNumber);
        }
        catch {
            throw new NotImplementedException($"Please implement the (static) PhoneNumber.Analyze() method");
        }
        
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo)
    {
        try {
            return phoneNumberInfo.IsFake;
        }
        catch {
            throw new NotImplementedException($"Please implement the (static) PhoneNumber.IsFake() method");
        }
    }
}
