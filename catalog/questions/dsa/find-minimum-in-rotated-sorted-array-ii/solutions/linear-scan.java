class Solution {
    public int findMin(int[] nums) {
        int smallest = nums[0];
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            if (value < smallest) {
                smallest = value;
            }
        }
        return smallest;
    }
}
