class Solution {
    public int leastScore(int[] values) {
        int n = values.length;
        int best = Integer.MAX_VALUE;
        for (int first = 0; first < n - 1; first++) {
            for (int second = first + 1; second < n; second++) {
                int lowest = Integer.MAX_VALUE;
                int highest = Integer.MIN_VALUE;
                for (int k = 0; k < n; k++) {
                    if (k == first || k == second) continue;
                    lowest = Math.min(lowest, values[k]);
                    highest = Math.max(highest, values[k]);
                }
                int spread = highest - lowest;
                best = Math.min(best, spread);
            }
        }
        // The changed values copy a kept one, so the low score is 0 and the spread is the whole score.
        return best;
    }
}
