class Solution {
    public int countSubarrays(int[] nums) {
        int count = 0;
        for (int i = 0; i + 2 < nums.length; i++) {
            int first = nums[i], middle = nums[i + 1], third = nums[i + 2];
            int ends = first + third;
            int doubled = 2 * ends;
            if (doubled == middle) count++;
        }
        return count;
    }
}
