class Solution {
    public int maxPartitionValue(int[] nums, int k) {
        int n = nums.length;
        final int NEG = Integer.MIN_VALUE / 2;
        int[] prev = new int[n + 1];
        Arrays.fill(prev, NEG);
        prev[0] = 0;
        for (int i = 1; i <= k; i++) {
            int[] cur = new int[n + 1];
            Arrays.fill(cur, NEG);
            for (int j = i; j <= n; j++) {
                int lo = nums[j - 1], hi = nums[j - 1], total = 0, best = NEG;
                for (int p = j - 1; p >= i - 1; p--) {
                    int x = nums[p];
                    total += x;
                    lo = Math.min(lo, x);
                    hi = Math.max(hi, x);
                    if (prev[p] != NEG) {
                        best = Math.max(best, prev[p] + total - lo + hi);
                    }
                }
                cur[j] = best;
            }
            prev = cur;
        }
        return prev[n];
    }
}
