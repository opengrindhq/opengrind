class Solution {
    public void moveZeroes(int[] nums) {
        // After each walk, the place at last is settled.
        for (int last = nums.length - 1; last > 0; last--) {
            for (int i = 0; i < last; i++) {
                int right = i + 1;
                if (nums[i] == 0 && nums[right] != 0) {
                    nums[i] = nums[right];
                    nums[right] = 0;
                }
            }
        }
    }
}
