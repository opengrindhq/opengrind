import java.util.Arrays;

class Solution {
    public long maximumTotalCost(int[] nums) {
        int n = nums.length;
        long[] best = new long[n + 1];  // best[i]: largest total for the first i elements
        Arrays.fill(best, Long.MIN_VALUE / 4);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            long before = best[start];
            long cost = 0;
            for (int end = start; end < n; end++) {
                int place = end - start;
                cost += place % 2 == 0 ? (long) nums[end] : -(long) nums[end];
                long total = before + cost;
                int taken = end + 1;
                long old = best[taken];
                best[taken] = Math.max(old, total);
            }
        }
        return best[n];
    }
}
