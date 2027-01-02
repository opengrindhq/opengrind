class Solution {
    public int findMinimum(int[] nums) {
        int answer = nums[0];
        for (int i = 0; i < nums.length; i++) {
            // Move j along until it meets a value smaller than nums[i], or runs off the end.
            int j = 0;
            while (j < nums.length && nums[j] >= nums[i]) {
                j++;
            }
            if (j == nums.length) { // nothing is smaller than nums[i]
                answer = nums[i];
                break;
            }
        }
        return answer;
    }
}
