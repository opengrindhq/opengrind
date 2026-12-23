class Solution {
    public int singleNonDuplicate(int[] nums) {
        // Walk the pairs from the left; the first two that don't match start with the single value.
        for (int i = 0; i + 1 < nums.length; i += 2) {
            int value = nums[i], after = nums[i + 1];
            if (value != after) return value;
        }
        return nums[nums.length - 1];  // every pair matched, so the last value is alone
    }
}
