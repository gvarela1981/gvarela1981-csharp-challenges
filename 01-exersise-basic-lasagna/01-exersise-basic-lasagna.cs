class Lasagna
{
    // DONE: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven() {
        // Returns Total amount of time of Lasagna in Oven
        return 40;
    }

    // DONE: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int minutesInOven) {
        // Returns Minutes expected to remain in Oven
        return this.ExpectedMinutesInOven() - minutesInOven; // TODO: Catch negative minutes results
    }

    // DONE: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int numberOfLayers) {
        // Returns amount of time spent cooking if each layer took 2 minutes
        return numberOfLayers * 2; // TODO: Catch negative numberOfLayers
    }

    // DONE: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int numberOfLayers, int minutesInOven) {
        // Returns amount of time spent preparing the lasagna and cooking in the Oven
        return PreparationTimeInMinutes(numberOfLayers) + minutesInOven; // TODO: Catch negative numbers
    }
}