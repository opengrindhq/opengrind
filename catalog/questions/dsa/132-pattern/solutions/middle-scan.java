class Solution {
    public boolean find132pattern(int[] nums) {
        int low = Integer.MAX_VALUE;  // the smallest value before j
        int n = nums.length;
        for (int j = 0; j < n; j++) {
            int high = nums[j];
            for (int k = j + 1; k < n; k++) {
                if (low < nums[k] && nums[k] < high) {
                    return true;
                }
            }
            low = Math.min(low, high);
        }
        return false;
    }
}
