class Solution {
    public int countSubsets(int[] arr, int k) {
        final long MOD = 1000000007L;
        long[] ways = new long[k + 1];
        ways[0] = 1;
        for (int value : arr) {
            for (int total = k; total >= value; total--)
                ways[total] = (ways[total] + ways[total - value]) % MOD;
        }
        return (int) ways[k];
    }
}
