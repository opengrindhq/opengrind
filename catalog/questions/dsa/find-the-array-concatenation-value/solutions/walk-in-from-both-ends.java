class Solution {
    public long findTheArrayConcVal(int[] nums) {
        int left = 0, right = nums.length - 1;
        long total = 0;
        while (left < right) {
            String front = String.valueOf(nums[left]), back = String.valueOf(nums[right]);
            String joined = front + back;
            total += Long.parseLong(joined);
            left++;
            right--;
        }
        if (left == right) total += nums[left];  // one number is left, with no partner
        return total;
    }
}
