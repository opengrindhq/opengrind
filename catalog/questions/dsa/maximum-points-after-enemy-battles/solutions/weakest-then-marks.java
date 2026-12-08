class Solution {
    public long maximumPoints(int[] enemyEnergies, int currentEnergy) {
        long weakest = Long.MAX_VALUE;
        long total = 0;
        for (int energy : enemyEnergies) {
            weakest = Math.min(weakest, energy);
            total += energy;
        }
        if (currentEnergy < weakest) return 0;
        // The first attack on the weakest enemy is paid for once; all the energy after that buys more attacks on it.
        return (currentEnergy + total) / weakest - 1;
    }
}
