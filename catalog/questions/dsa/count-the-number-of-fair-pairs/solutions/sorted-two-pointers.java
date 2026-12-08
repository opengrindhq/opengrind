class Solution {
    public long countFairPairs(int[] nums, int lower, int upper) {
        int[] values = nums.clone();
        Arrays.sort(values);
        return atMost(values, upper) - atMost(values, (long) lower - 1);
    }

    // Pairs whose sum is at most limit. The two ends walk inward.
    private long atMost(int[] values, long limit) {
        long total = 0;
        int lo = 0, hi = values.length - 1;
        while (lo < hi) {
            if (values[lo] + (long) values[hi] <= limit) {
                total += hi - lo;
                lo++;
            } else {
                hi--;
            }
        }
        return total;
    }
}
