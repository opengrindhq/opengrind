class Solution {
    public long putMarbles(int[] weights, int k) {
        int n = weights.length;
        long highest = Long.MIN_VALUE, lowest = Long.MAX_VALUE;
        // Every way to choose k - 1 cuts. A cut at i falls between marble i and marble i + 1.
        int[] cuts = new int[k - 1];
        for (int j = 0; j < k - 1; j++) cuts[j] = j;
        while (true) {
            // The first marble starts a piece and the last one ends a piece.
            long first_sum = weights[0], last_sum = weights[n - 1];
            for (int cut : cuts) {
                last_sum += weights[cut];
                first_sum += weights[cut + 1];
            }
            long score = first_sum + last_sum;
            highest = Math.max(highest, score);
            lowest = Math.min(lowest, score);
            // The next choice: raise the last cut that still can move, and restart the ones after it.
            int j = k - 2;
            while (j >= 0 && cuts[j] == n - k + j) j--;
            if (j < 0) return highest - lowest;
            cuts[j]++;
            for (int m = j + 1; m < k - 1; m++) cuts[m] = cuts[m - 1] + 1;
        }
    }
}
