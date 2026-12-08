class Solution {
    public int[] resultsArray(int[] nums, int k) {
        int[] results = new int[nums.length - k + 1];
        int streak = 0;  // how many values in a row, ending here, each rose by exactly one
        for (int i = 0; i < nums.length; i++) {
            streak = (i > 0 && nums[i] == nums[i - 1] + 1) ? streak + 1 : 1;
            if (i >= k - 1) results[i - k + 1] = streak >= k ? nums[i] : -1;
        }
        return results;
    }
}
