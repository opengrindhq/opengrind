import java.util.Arrays;

class Solution {
    public int minSegmentEndSum(int[] nums, int[] targets) {
        final long INF = Long.MAX_VALUE / 4;
        int n = nums.length;
        // before[i]: least total for the first i numbers, cut into the pieces handled so far
        long[] before = new long[n + 1];
        Arrays.fill(before, INF);
        before[0] = 0;
        for (int t : targets) {
            long[] after = new long[n + 1];
            Arrays.fill(after, INF);
            int[] ands = new int[n];  // ands[start]: the AND of nums[start..end]
            for (int end = 0; end < n; end++) {
                int x = nums[end];
                ands[end] = x;
                long cheapest = INF;
                for (int start = 0; start <= end; start++) {
                    ands[start] &= x;
                    if (ands[start] == t) cheapest = Math.min(cheapest, before[start]);
                }
                // this piece ends at nums[end], so it is worth x
                if (cheapest < INF) {
                    long total = cheapest + x;
                    after[end + 1] = total;
                }
            }
            before = after;
        }
        return before[n] < INF ? (int) before[n] : -1;
    }
}
