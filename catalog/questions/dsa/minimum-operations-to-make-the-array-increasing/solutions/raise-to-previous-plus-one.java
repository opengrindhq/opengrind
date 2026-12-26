class Solution {
    public int minOperations(int[] nums) {
        int ops = 0;
        int prev = nums[0];
        for (int i = 1; i < nums.length; i++) {
            if (nums[i] <= prev) {
                int raised = prev + 1;
                int added = raised - nums[i];
                ops += added;
                prev = raised;
            } else {
                prev = nums[i];
            }
        }
        return ops;
    }
}
