class Solution {
    public int[] repeatedRangeSums(int[] nums, int[][] queries) {
        long mod = 1000000007L;
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + nums[i];
        }
        long copySum = prefix[n];
        int[] out = new int[queries.length];
        for (int k = 0; k < queries.length; k++) {
            long l = queries[k][0], r = queries[k][1];
            long ans = (upto(prefix, n, copySum, r, mod) - upto(prefix, n, copySum, l - 1, mod)) % mod;
            if (ans < 0) ans += mod;
            out[k] = (int) ans;
        }
        return out;
    }

    private long upto(long[] prefix, int n, long copySum, long x, long mod) {
        long copies = x / n;
        int rem = (int) (x % n);
        return ((copies % mod) * (copySum % mod) + prefix[rem]) % mod;
    }
}
