class Solution {
    private static final long MOD = 1_000_000_007L;

    public int maximumScore(int[] nums, int k) {
        int n = nums.length;
        int top = 1;
        for (int v : nums) top = Math.max(top, v);
        int[] omega = new int[top + 1];
        for (int p = 2; p <= top; p++)
            if (omega[p] == 0)
                for (int m = p; m <= top; m += p) omega[m]++;

        int[] score = new int[n];
        for (int i = 0; i < n; i++) score[i] = omega[nums[i]];

        long[] times = new long[n];
        for (int i = 0; i < n; i++) {
            int lo = i;
            while (lo > 0 && score[lo - 1] < score[i]) lo--;
            int hi = i;
            while (hi < n - 1 && score[hi + 1] <= score[i]) hi++;
            long starts = i - lo + 1;
            long ends = hi - i + 1;
            long blocks = starts * ends;  // any start goes with any end
            times[i] = blocks;
        }

        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> nums[b] - nums[a]);

        long result = 1;
        long remaining = k;
        for (int i : order) {
            if (remaining == 0) break;
            long take = Math.min(remaining, times[i]);
            result = result * power(nums[i], take) % MOD;
            remaining -= take;
        }
        return (int) result;
    }

    private long power(long base, long exp) {
        long r = 1;
        long b = base % MOD;
        while (exp > 0) {
            if ((exp & 1) == 1) r = r * b % MOD;
            b = b * b % MOD;
            exp >>= 1;
        }
        return r;
    }
}
