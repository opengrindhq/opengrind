class Solution {
    public long numberOfSubsequences(int[] nums) {
        int n = nums.length;
        Map<Double, Long> leftTally = new HashMap<>();
        long total = 0;
        for (int r = 0; r < n; r++) {
            // Quotients nums[s] / nums[r] for every s at least two places after r.
            Map<Double, Long> right = new HashMap<>();
            for (int s = r + 2; s < n; s++) {
                right.merge((double) nums[s] / nums[r], 1L, Long::sum);
            }
            for (Map.Entry<Double, Long> entry : right.entrySet()) {
                total += leftTally.getOrDefault(entry.getKey(), 0L) * entry.getValue();
            }
            // The next r needs the left picks for q = r - 1 (p at most q - 2) in the tally.
            int q = r - 1;
            for (int p = 0; p < q - 1; p++) {
                leftTally.merge((double) nums[p] / nums[q], 1L, Long::sum);
            }
        }
        return total;
    }
}
