class Solution {
    public int maxScoreSightseeingPair(int[] values) {
        int best = 0; // every neighbouring pair scores at least 1 + 1 - 1 = 1
        int n = values.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int steps = j - i;
                int score = values[i] + values[j] - steps;
                best = Math.max(best, score);
            }
        }
        return best;
    }
}
