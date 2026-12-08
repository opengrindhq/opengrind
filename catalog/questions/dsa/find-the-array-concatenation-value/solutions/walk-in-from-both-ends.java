class Solution {
    public long findTheArrayConcVal(int[] nums) {
        long total = 0;
        int left = 0;
        int right = nums.length - 1;
        while (left < right) {
            total += Long.parseLong(nums[left] + "" + nums[right]);
            left++;
            right--;
        }
        if (left == right) total += nums[left];
        return total;
    }
}
