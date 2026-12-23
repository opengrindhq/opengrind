import java.util.Arrays;

class Solution {
    public int splitArray(int[] nums, int k) {
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + nums[i];
        }
        final long INF = Long.MAX_VALUE;
        // best[i]: smallest largest-part sum for the first i numbers, using the parts counted so far.
        long[] best = new long[n + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int count = 1; count <= k; count++) {
            // fewer: the same scores with one part fewer.
            long[] fewer = best;
            best = new long[n + 1];
            Arrays.fill(best, INF);
            for (int i = 1; i <= n; i++) {
                // The last part starts at nums[p], after the first p numbers.
                for (int p = 0; p < i; p++) {
                    long front = fewer[p];
                    long last = prefix[i] - prefix[p];
                    long score = Math.max(front, last);
                    best[i] = Math.min(best[i], score);
                }
            }
        }
        return (int) best[n];
    }
}
