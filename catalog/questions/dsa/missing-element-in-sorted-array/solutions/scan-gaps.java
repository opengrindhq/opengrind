class Solution {
    public int missingElement(int[] nums, int k) {
        // k is how many missing numbers are still to go. Each gap that is too small uses up some of them.
        for (int i = 1; i < nums.length; i++) {
            int before = nums[i - 1];
            int gap = nums[i] - before - 1;
            if (k <= gap) {
                int answer = before + k;
                return answer;
            }
            k -= gap;
        }
        // Past the last value every number is missing.
        int answer = nums[nums.length - 1] + k;
        return answer;
    }
}
