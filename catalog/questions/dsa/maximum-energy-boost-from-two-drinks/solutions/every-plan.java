class Solution {
    public long maxEnergyBoost(int[] energyDrinkA, int[] energyDrinkB) {
        int last = energyDrinkA.length - 1;
        long endsA = bestEnding(energyDrinkA, energyDrinkB, 'A', last);
        long endsB = bestEnding(energyDrinkA, energyDrinkB, 'B', last);
        return Math.max(endsA, endsB);
    }

    // The most energy from hour 0 to this hour, when this hour's drink is `drink`.
    private long bestEnding(int[] energyDrinkA, int[] energyDrinkB, char drink, int hour) {
        long boost = drink == 'A' ? energyDrinkA[hour] : energyDrinkB[hour];
        char other = drink == 'A' ? 'B' : 'A';
        long best = boost;
        for (int back = 1; back <= 2; back++) {
            // One hour back we drank the same drink. Two hours back it was the other one.
            char pick = back == 1 ? drink : other;
            int then = hour - back;
            if (then >= 0) {
                long past = bestEnding(energyDrinkA, energyDrinkB, pick, then);
                long total = boost + past;
                best = Math.max(best, total);
            }
        }
        return best;
    }
}
