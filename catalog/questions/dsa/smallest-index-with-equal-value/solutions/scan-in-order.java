class Solution {
    public int smallestEqual(int[] nums) {
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            int remainder = i % 10;
            if (remainder == value) return i;
        }
        return -1;
    }
}
