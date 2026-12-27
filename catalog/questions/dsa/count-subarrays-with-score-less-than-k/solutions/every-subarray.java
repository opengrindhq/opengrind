class Solution {
    public long countSubarrays(int[] nums, long k) {
        long total = 0;
        for (int start = 0; start < nums.length; start++) {
            long runSum = 0;
            for (int end = start; end < nums.length; end++) {
                runSum += nums[end];
                int length = end - start + 1;
                long score = runSum * length;
                if (score < k) total++;
            }
        }
        return total;
    }
}
