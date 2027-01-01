class Solution {
    public int minimumCost(int[] nums) {
        int lowest = Integer.MAX_VALUE, second = Integer.MAX_VALUE;
        for (int i = 1; i < nums.length; i++) {
            int value = nums[i];
            if (value < lowest) {
                second = lowest;
                lowest = value;
            } else if (value < second) {
                second = value;
            }
        }
        int total = nums[0] + lowest + second;
        return total;
    }
}
