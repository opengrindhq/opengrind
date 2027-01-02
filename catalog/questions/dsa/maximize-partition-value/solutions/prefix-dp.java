class Solution {
    public int maxPartitionValue(int[] nums, int k) {
        int n = nums.length;
        final int NEG = Integer.MIN_VALUE / 2; // marks a prefix that can't be split into this many parts
        int[] prev = new int[n + 1];
        Arrays.fill(prev, NEG);
        prev[0] = 0;
        for (int parts = 1; parts <= k; parts++) {
            // cur[end] is the best total for the first end numbers in this many parts; prev is for one part fewer.
            int[] cur = new int[n + 1];
            Arrays.fill(cur, NEG);
            for (int end = parts; end <= n; end++) {
                int lo = nums[end - 1], hi = nums[end - 1], total = 0;
                for (int start = end - 1; start >= parts - 1; start--) {
                    // The last part now runs from start to end - 1.
                    int x = nums[start];
                    total += x;
                    lo = Math.min(lo, x);
                    hi = Math.max(hi, x);
                    int before = prev[start];
                    if (before != NEG) {
                        int value = total - lo + hi;
                        int together = before + value;
                        cur[end] = Math.max(cur[end], together);
                    }
                }
            }
            prev = cur;
        }
        return prev[n];
    }
}
