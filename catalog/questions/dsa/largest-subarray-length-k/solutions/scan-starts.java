class Solution {
    public int[] largestSubarray(int[] nums, int k) {
        int last = nums.length - k; // the last start with room for k numbers
        int best = 0;
        for (int start = 1; start <= last; start++) {
            // No value repeats, so the first numbers of two windows always differ.
            if (nums[start] > nums[best]) best = start;
        }
        return Arrays.copyOfRange(nums, best, best + k);
    }
}
