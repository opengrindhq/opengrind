class Solution {
    private static final long MOD = 1_000_000_007L;

    // The sum for the subsequence that ends at `last`, and for every longer one that starts with it.
    private long extend(int[] nums, int k, int last, int size, int low, int high) {
        long share = (long) low + high;
        if (size < k) {
            for (int nxt = last + 1; nxt < nums.length; nxt++) {
                int value = nums[nxt];
                share += extend(nums, k, nxt, size + 1, Math.min(low, value), Math.max(high, value));
            }
        }
        return share % MOD;
    }

    public int minMaxSums(int[] nums, int k) {
        long total = 0;
        for (int first = 0; first < nums.length; first++) {
            long added = extend(nums, k, first, 1, nums[first], nums[first]);
            total = (total + added) % MOD;
        }
        return (int) total;
    }
}
