class Solution {
    private static final long MOD = 1000000007L;
    private long result;

    public int magicalProductSum(int m, int k, int[] nums) {
        result = 0;
        extend(m, k, nums, 0, 0, 1);
        return (int) result;
    }

    private void extend(int m, int k, int[] nums, int picked, long powerSum, long product) {
        if (picked == m) {
            int ones = Long.bitCount(powerSum);
            if (ones == k) result = (result + product) % MOD;
            return;
        }
        for (int position = 0; position < nums.length; position++)
            extend(m, k, nums, picked + 1, powerSum + (1L << position), product * nums[position] % MOD);
    }
}
