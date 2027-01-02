class Solution {
    public int leastScore(int[] values) {
        int[] ordered = values.clone();
        Arrays.sort(ordered);
        int n = ordered.length;
        int best = ordered[n - 1] - ordered[0];
        // Two values are changed: `start` of them are the smallest, the rest are the largest.
        for (int start = 0; start < 3; start++) {
            int end = start + n - 3;
            int spread = ordered[end] - ordered[start];
            best = Math.min(best, spread);
        }
        // A changed value can copy a kept one, so the low score is 0 and the spread is the whole score.
        return best;
    }
}
