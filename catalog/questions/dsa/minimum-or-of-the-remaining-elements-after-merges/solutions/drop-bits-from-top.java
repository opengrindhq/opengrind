class Solution {
    public int minOrAfterOperations(int[] nums, int k) {
        int n = nums.length;
        int ans = (1 << 30) - 1;
        for (int bit = 29; bit >= 0; bit--) {
            int candidate = ans & ~(1 << bit);
            if (fits(nums, k, candidate)) ans = candidate;
        }
        return ans;
    }

    // Fewest merges that leave every value using only allowed bits; a piece closes as soon as its AND fits.
    private static boolean fits(int[] nums, int k, int allowed) {
        int n = nums.length;
        int segments = 0;
        int cur = -1;  // all bits set
        for (int x : nums) {
            cur &= x;
            if ((cur & ~allowed) == 0) {
                segments++;
                cur = -1;
            }
        }
        if (segments == 0) return false;
        return n - segments <= k;
    }
}
