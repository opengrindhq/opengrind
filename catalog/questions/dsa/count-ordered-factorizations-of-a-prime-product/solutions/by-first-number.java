class Solution {
    public int countFactorizations(int[] nums) {
        final long MOD = 1000000007L;
        // A divisor of X is one exponent per prime. Read them as digits, nums[0] first, and it gets a code.
        int size = 1;
        for (int a : nums) size *= a + 1;
        int[][] divisors = new int[size][];
        for (int code = 0; code < size; code++) divisors[code] = split(code, nums);
        // count[code]: ordered sequences whose product is that divisor. The empty sequence makes 1.
        long[] count = new long[size];
        count[0] = 1;
        for (int code = 1; code < size; code++) {
            int[] have = divisors[code];
            long total = 0;
            // The first number takes something, so what is left is a smaller divisor of this one.
            for (int left = 0; left < code; left++) {
                int[] kept = divisors[left];
                boolean fits = true;
                for (int i = 0; i < nums.length; i++) {
                    if (kept[i] > have[i]) fits = false;
                }
                if (fits) total = (total + count[left]) % MOD;
            }
            count[code] = total;
        }
        return (int) count[size - 1];
    }

    private static int[] split(int code, int[] nums) {
        int[] exponents = new int[nums.length];
        for (int i = 0; i < nums.length; i++) {
            exponents[i] = code % (nums[i] + 1);
            code /= nums[i] + 1;
        }
        return exponents;
    }
}
