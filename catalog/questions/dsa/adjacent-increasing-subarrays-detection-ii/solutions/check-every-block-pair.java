class Solution {
    public int maxIncreasingSubarrays(int[] nums) {
        int n = nums.length;
        int best = 0;
        for (int a = 0; a < n; a++) {
            // longest: the largest k that works when the first block starts at position a.
            int longest = 0;
            for (int k = 1; k <= n; k++) {
                int b = a + k;
                if (b + k > n) {
                    break;
                }
                boolean firstOk = rises(nums, a, k);
                boolean secondOk = rises(nums, b, k);
                if (firstOk && secondOk) {
                    longest = k;
                }
            }
            best = Math.max(best, longest);
        }
        return best;
    }

    // Is each number in the block larger than the one before it?
    private boolean rises(int[] nums, int start, int k) {
        for (int t = start; t < start + k - 1; t++) {
            if (nums[t] >= nums[t + 1]) {
                return false;
            }
        }
        return true;
    }
}
