class Solution {
    public int repeatedNTimes(int[] nums) {
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i];
            int count = 0; // reads the whole array
            for (int y : nums) {
                if (y == x) count++;
            }
            if (count > 1) return x;
        }
        return -1;
    }
}
