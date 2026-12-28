class Solution {
    public int sumOfFlooredPairs(int[] nums) {
        final long MOD = 1_000_000_007L;
        long total = 0;
        for (int a : nums) {
            for (int b : nums) {
                int quotient = a / b;
                total += quotient;
            }
        }
        return (int) (total % MOD);
    }
}
