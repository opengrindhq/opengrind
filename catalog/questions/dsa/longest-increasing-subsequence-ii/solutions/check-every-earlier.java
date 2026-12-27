class Solution {
    public int lengthOfLIS(int[] nums, int k) {
        int[] best = new int[nums.length];  // best[i] is the longest valid subsequence that ends at nums[i]
        int longest = 0;
        for (int i = 0; i < nums.length; i++) {
            int v = nums[i];
            int low = Math.max(v - k, 0);  // v can follow any value from low up to v - 1
            int found = 0;
            for (int j = 0; j < i; j++) {
                if (low <= nums[j] && nums[j] < v) found = Math.max(found, best[j]);
            }
            int length = found + 1;
            best[i] = length;
            longest = Math.max(longest, length);
        }
        return longest;
    }
}
