class Solution {
    public int[] rearrangeArray(int[] nums) {
        int[] result = new int[nums.length];
        int even = 0;  // the next free even place, for a positive value
        int odd = 1;   // the next free odd place, for a negative value
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] > 0) {
                result[even] = nums[i];
                even += 2;
            } else {
                result[odd] = nums[i];
                odd += 2;
            }
        }
        return result;
    }
}
