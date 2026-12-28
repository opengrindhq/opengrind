class Solution {
    public int[] arrayChange(int[] nums, int[][] operations) {
        for (int[] op : operations) {
            int oldValue = op[0], newValue = op[1];
            for (int i = 0; i < nums.length; i++) {
                if (nums[i] == oldValue) {
                    nums[i] = newValue;
                    break;
                }
            }
        }
        return nums;
    }
}
