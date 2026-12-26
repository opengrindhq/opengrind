class Solution {
    public long maximumHappinessSum(int[] happiness, int k) {
        int[] ranked = happiness.clone();
        Arrays.sort(ranked);
        long total = 0;
        for (int turn = 0; turn < k; turn++) {
            // The child picked on this turn has lost 1 on each earlier turn, but never goes below 0.
            int value = ranked[ranked.length - 1 - turn];
            int worth = Math.max(value - turn, 0);
            total += worth;
        }
        return total;
    }
}
