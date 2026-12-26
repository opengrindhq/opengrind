class Solution {
    public boolean isArraySpecial(int[] nums) {
        for (int i = 1; i < nums.length; i++) {
            // The sum of two numbers is odd exactly when one is even and the other is odd.
            if ((nums[i - 1] + nums[i]) % 2 == 0) return false;
        }
        return true;
    }
}
