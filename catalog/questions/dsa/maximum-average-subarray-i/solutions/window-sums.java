class Solution {
    public double findMaxAverage(int[] nums, int k) {
        long best = Long.MIN_VALUE;
        for (int start = 0; start + k <= nums.length; start++) {
            long total = 0;  // every number of this block, from scratch
            for (int j = start; j < start + k; j++) total += nums[j];
            if (total > best) best = total;
        }
        return (double) best / k;
    }
}
