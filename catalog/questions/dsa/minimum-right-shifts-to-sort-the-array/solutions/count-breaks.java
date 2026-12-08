class Solution {
    public int minimumRightShifts(int[] nums) {
        int n = nums.length;
        // Positions where a value is bigger than the one after it, wrapping from the last value to the first.
        int breaks = 0, at = -1;
        for (int i = 0; i < n; i++) {
            if (nums[i] > nums[(i + 1) % n]) {
                breaks++;
                at = i;
            }
        }
        if (breaks == 0) return 0;
        if (breaks > 1) return -1;
        // The smallest value sits right after the single break and must travel to index 0.
        return n - 1 - at;
    }
}
