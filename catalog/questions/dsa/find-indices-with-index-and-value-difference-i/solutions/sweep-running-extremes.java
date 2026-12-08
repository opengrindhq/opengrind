class Solution {
    public int[] findIndices(int[] nums, int indexDifference, int valueDifference) {
        int low = -1, high = -1;
        for (int j = indexDifference; j < nums.length; j++) {
            int i = j - indexDifference;
            if (low == -1 || nums[i] < nums[low]) low = i;
            if (high == -1 || nums[i] > nums[high]) high = i;
            if (nums[j] - nums[low] >= valueDifference) return new int[]{low, j};
            if (nums[high] - nums[j] >= valueDifference) return new int[]{high, j};
        }
        return new int[]{-1, -1};
    }
}
