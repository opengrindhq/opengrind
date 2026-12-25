class Solution {
    public int findPoisonedDuration(int[] timeSeries, int duration) {
        // No later strike resets the last one, so it always counts in full.
        int total = duration;
        for (int i = 0; i + 1 < timeSeries.length; i++) {
            int strike = timeSeries[i], nextStrike = timeSeries[i + 1];
            int gap = nextStrike - strike;
            // The poison ends when it runs out or when the next strike resets it, whichever comes first.
            int added = Math.min(duration, gap);
            total += added;
        }
        return total;
    }
}
