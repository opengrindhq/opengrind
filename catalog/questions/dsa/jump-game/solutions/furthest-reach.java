class Solution {
    public boolean canJump(int[] nums) {
        int last = nums.length - 1;
        int reach = 0;
        for (int i = 0; i < nums.length; i++) {
            if (i > reach) {
                return false;
            }
            reach = Math.max(reach, i + nums[i]);
            if (reach >= last) {
                return true;
            }
        }
        return false;
    }
}
