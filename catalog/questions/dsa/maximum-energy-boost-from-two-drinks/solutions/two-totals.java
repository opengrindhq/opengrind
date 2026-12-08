class Solution {
    public long maxEnergyBoost(int[] energyDrinkA, int[] energyDrinkB) {
        int n = energyDrinkA.length;
        long[] endsA = new long[n];
        long[] endsB = new long[n];
        for (int i = 0; i < n; i++) {
            long stayA = i >= 1 ? endsA[i - 1] : 0;
            long switchA = i >= 2 ? endsB[i - 2] : 0;
            endsA[i] = energyDrinkA[i] + Math.max(stayA, switchA);
            long stayB = i >= 1 ? endsB[i - 1] : 0;
            long switchB = i >= 2 ? endsA[i - 2] : 0;
            endsB[i] = energyDrinkB[i] + Math.max(stayB, switchB);
        }
        return Math.max(endsA[n - 1], endsB[n - 1]);
    }
}
