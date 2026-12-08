class Solution {
    public long countSubarrays(int[] nums, long k) {
        long total = 0, runSum = 0;
        int left = 0;
        for (int right = 0; right < nums.length; right++) {
            runSum += nums[right];
            while (runSum * (right - left + 1) >= k) {
                runSum -= nums[left];
                left++;
            }
            total += right - left + 1;
        }
        return total;
    }
}
