class Solution {
    private static final long MOD = 1_000_000_007L;

    private long powerOfTwo(int exponent) {
        long result = 1, base = 2;
        while (exponent > 0) {
            if ((exponent & 1) == 1) result = result * base % MOD;
            base = base * base % MOD;
            exponent >>= 1;
        }
        return result;
    }

    public int sumSubseqWidths(int[] nums) {
        Arrays.sort(nums);
        int n = nums.length;
        long total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int low = nums[i], high = nums[j];
                long width = high - low;
                int between = j - i - 1;
                long ways = powerOfTwo(between); // each value between them is in or out
                long added = width * ways;
                total = (total + added) % MOD;
            }
        }
        return (int) total;
    }
}
