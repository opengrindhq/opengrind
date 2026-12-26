class Solution {
    public int[] reverseArray(int[] nums) {
        int left = 0, right = nums.length - 1;
        while (left < right) {
            int first = nums[left], last = nums[right];
            nums[left] = last;
            nums[right] = first;
            left++;
            right--;
        }
        return nums;
    }
}
