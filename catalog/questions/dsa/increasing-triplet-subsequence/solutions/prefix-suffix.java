class Solution {
    public boolean increasingTriplet(int[] nums) {
        int n = nums.length;
        int[] smallestBefore = new int[n];
        int low = nums[0];
        for (int j = 0; j < n; j++) {
            smallestBefore[j] = low;
            low = Math.min(low, nums[j]);
        }
        int largestAfter = nums[n - 1];
        for (int j = n - 1; j >= 0; j--) {
            if (smallestBefore[j] < nums[j] && nums[j] < largestAfter) return true;
            largestAfter = Math.max(largestAfter, nums[j]);
        }
        return false;
    }
}
