class Solution {
    public int numSubarrayBoundedMax(int[] nums, int left, int right) {
        int total = 0, lastBlocker = -1, lastInside = -1;
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] > right) lastBlocker = i;
            else if (nums[i] >= left) lastInside = i;
            int starts = Math.max(0, lastInside - lastBlocker);
            total += starts;
        }
        return total;
    }
}
