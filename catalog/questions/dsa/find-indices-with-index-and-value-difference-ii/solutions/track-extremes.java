class Solution {
    public int[] findIndices(int[] nums, int indexDifference, int valueDifference) {
        // positions of the smallest and largest value among the allowed earlier positions
        int low = -1, high = -1;
        for (int j = indexDifference; j < nums.length; j++) {
            int i = j - indexDifference;
            if (low < 0 || nums[i] < nums[low]) low = i;
            if (high < 0 || nums[i] > nums[high]) high = i;
            if (Math.abs(nums[j] - nums[low]) >= valueDifference) return new int[] {low, j};
            if (Math.abs(nums[j] - nums[high]) >= valueDifference) return new int[] {high, j};
        }
        return new int[] {-1, -1};
    }
}
