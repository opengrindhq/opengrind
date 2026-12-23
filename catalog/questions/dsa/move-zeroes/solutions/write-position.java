class Solution {
    public void moveZeroes(int[] nums) {
        int write = 0;  // the next free place at the front, never past read
        for (int read = 0; read < nums.length; read++) {
            if (nums[read] != 0) {
                nums[write] = nums[read];
                write++;
            }
        }
        for (int i = write; i < nums.length; i++) nums[i] = 0;
    }
}
