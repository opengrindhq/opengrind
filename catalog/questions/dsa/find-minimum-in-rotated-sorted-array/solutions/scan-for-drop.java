class Solution {
    public int findMin(int[] nums) {
        for (int i = 1; i < nums.length; i++) {
            int before = nums[i - 1], value = nums[i];
            // The only place the list steps down is just before its smallest value.
            if (value < before) return value;
        }
        // No drop: the list was never moved, so it climbs from its first value.
        return nums[0];
    }
}
