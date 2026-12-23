class Solution {
    public int singleNonDuplicate(int[] nums) {
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i], count = 0;
            for (int other : nums) {
                if (other == value) count++;
            }
            if (count == 1) return value;
        }
        return nums[nums.length - 1];
    }
}
