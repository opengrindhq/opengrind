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
            // How many good subsequences end one below x and one above it, and their totals.
            long low = cnt[i - 1];
            long high = cnt[i + 1];
            long lowTotal = tot[i - 1];
            long highTotal = tot[i + 1];
            // Each one that x joins keeps its old sum and gains x.
            long fromLow = lowTotal + x * low;
            long fromHigh = highTotal + x * high;
            // The new element alone counts too.
            long ways = 1 + low + high;
            long sums = (x + fromLow + fromHigh) % MOD;
            cnt[i] = (cnt[i] + ways) % MOD;
            tot[i] = (tot[i] + sums) % MOD;
            answer = (answer + sums) % MOD;
        }
        return (int) answer;
    }
}
