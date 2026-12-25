class Solution {
    public int countPairs(int[] nums, int target) {
        int count = 0;
        for (int i = 0; i < nums.length; i++) {
            for (int j = i + 1; j < nums.length; j++) {
                int pairSum = nums[i] + nums[j];
                if (pairSum < target) {
                    count++;
                }
            }
        }
        return count;
    }
}
