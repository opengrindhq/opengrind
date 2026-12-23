class Solution {
    public int reversePairs(int[] nums) {
        int count = 0;
        for (int i = 0; i < nums.length; i++) {
            for (int j = i + 1; j < nums.length; j++) {
                long twice = 2L * nums[j];  // twice an int may not fit in an int
                if (nums[i] > twice) count++;
            }
        }
        return count;
    }
}
