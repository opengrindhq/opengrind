class Solution {
    public int[] resultsArray(int[] nums, int k) {
        int[] result = new int[nums.length - k + 1];
        int run = 0;  // values in a row, ending here, that each step up by exactly one
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            if (i > 0 && value == nums[i - 1] + 1) {
                run++;
            } else {
                run = 1;
            }
            if (i >= k - 1) {
                result[i - k + 1] = run >= k ? value : -1;
            }
        }
        return result;
    }
}
