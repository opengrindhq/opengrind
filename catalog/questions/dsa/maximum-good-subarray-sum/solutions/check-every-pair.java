class Solution {
    public long maximumSubarraySum(int[] nums, int k) {
        long best = 0;
        boolean found = false;
        for (int i = 0; i < nums.length; i++) {
            long total = 0;
            for (int j = i; j < nums.length; j++) {
                total += nums[j];  // the sum of the run from i to j
                long gap = Math.abs((long) nums[i] - nums[j]);
                if (gap == k && (!found || total > best)) {
                    best = total;
                    found = true;
                }
            }
        }
        return found ? best : 0;
    }
}
