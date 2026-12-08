class Solution {
    public long maximumHappinessSum(int[] happiness, int k) {
        int[] ranked = happiness.clone();
        Arrays.sort(ranked);
        long total = 0;
        for (int turn = 0; turn < k; turn++) {
            // The child picked on this turn has lost one point for each earlier turn.
            int value = ranked[ranked.length - 1 - turn];
            total += Math.max(value - turn, 0);
        }
        return total;
    }
}
