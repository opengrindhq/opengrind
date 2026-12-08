class Solution {
    public int sumOfGoodSubsequences(int[] nums) {
        final long MOD = 1_000_000_007L;
        int maxValue = 0;
        for (int x : nums) {
            maxValue = Math.max(maxValue, x);
        }
        // Index v + 1 holds value v, so the neighbours v - 1 and v + 1 always have a cell.
        long[] cnt = new long[maxValue + 4];  // good subsequences that end with each value
        long[] tot = new long[maxValue + 4];  // their total sum
        long answer = 0;
        for (int x : nums) {
            int i = x + 1;
            // The new element alone, plus every good subsequence it can extend.
            long ways = 1 + cnt[i - 1] + cnt[i + 1];
            // Each extended subsequence gains x in its sum.
            long sums = (x + tot[i - 1] + (long) x * cnt[i - 1] + tot[i + 1] + (long) x * cnt[i + 1]) % MOD;
            cnt[i] = (cnt[i] + ways) % MOD;
            tot[i] = (tot[i] + sums) % MOD;
            answer = (answer + sums) % MOD;
        }
        return (int) answer;
    }
}
