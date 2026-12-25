class Solution {
    public long countFairPairs(int[] nums, int lower, int upper) {
        int[] values = nums.clone();
        Arrays.sort(values);
        long upToUpper = atMost(values, upper);
        long belowLower = atMost(values, (long) lower - 1);
        return upToUpper - belowLower;
    }

    // Pairs whose sum is at most limit. The two ends walk inward.
    private long atMost(int[] values, long limit) {
        long total = 0;
        int lo = 0, hi = values.length - 1;
        while (lo < hi) {
            int partners = hi - lo; // every position after lo, up to hi
            long pairSum = (long) values[lo] + values[hi];
            if (pairSum <= limit) {
                // Within the limit with the largest partner, so within it with every partner.
                total += partners;
                lo++;
            } else {
                hi--;
            }
        }
        return total;
    }
}
