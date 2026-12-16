class Solution {
    public boolean canJump(int[] nums) {
        int last = nums.length - 1;
        int reach = 0;
        for (int i = 0; i < nums.length; i++) {
            if (i > reach) {
                return false;
            }
            int far = i + nums[i];  // where the longest jump from here lands
            reach = Math.max(reach, far);
            if (reach >= last) {
                return true;
            }
        }
        return false;
    }
}
