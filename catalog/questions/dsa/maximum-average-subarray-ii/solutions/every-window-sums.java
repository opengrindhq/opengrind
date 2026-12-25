class Solution {
    public double maxAverage(int[] nums, int k) {
        // Try every run of at least k entries, using running totals for each sum.
        int n = nums.length;
        int[] prefix = new int[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        double best = Double.NEGATIVE_INFINITY;
        for (int start = 0; start < n; start++) {
            for (int end = start + k; end <= n; end++) {
                int total = prefix[end] - prefix[start];
                int length = end - start;
                double average = (double) total / length;
                if (average > best) best = average;
            }
        }
        return best;
    }
}
