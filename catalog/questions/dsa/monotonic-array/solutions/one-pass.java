class Solution {
    public boolean isMonotonic(int[] nums) {
        boolean rose = false, fell = false;
        for (int i = 1; i < nums.length; i++) {
            int prev = nums[i - 1], cur = nums[i];
            if (cur > prev) rose = true;
            else if (cur < prev) fell = true;
            if (rose && fell) return false;
        }
        return true;
    }
}
