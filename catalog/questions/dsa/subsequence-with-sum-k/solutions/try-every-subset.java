class Solution {
    public boolean hasSubsequenceWithSum(int[] nums, int k) {
        int n = nums.length;
        for (int mask = 0; mask < (1 << n); mask++) {
            // Each bit of mask says whether that number is in the group.
            int total = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) total += nums[i];
            }
            if (total == k) return true;
        }
        return false;
    }
}
