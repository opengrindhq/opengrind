class Solution {
    public long numberOfSubsequences(int[] nums) {
        int n = nums.length;
        Map<Double, Long> leftTally = new HashMap<>();
        long total = 0;
        for (int r = 0; r < n; r++) {
            // Quotients nums[s] / nums[r] for every s at least two places after r.
            Map<Double, Long> rightTally = new HashMap<>();
            for (int s = r + 2; s < n; s++) {
                double quotient = (double) nums[s] / nums[r];
                rightTally.merge(quotient, 1L, Long::sum);
            }
            long found = 0;
            for (Map.Entry<Double, Long> entry : rightTally.entrySet()) {
                long timesRight = entry.getValue();
                long timesLeft = leftTally.getOrDefault(entry.getKey(), 0L);
                found += timesLeft * timesRight;
            }
            total += found;
            // The next r needs the left picks for q = r - 1 (p at most q - 2) in the tally.
            int q = r - 1;
            for (int p = 0; p < q - 1; p++) {
                double joining = (double) nums[p] / nums[q];
                leftTally.merge(joining, 1L, Long::sum);
            }
        }
        return total;
    }
}
