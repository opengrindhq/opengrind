class Solution {
    public long maximumStrength(int[] nums, int k) {
        final long NEG = Long.MIN_VALUE / 4;
        int n = nums.length;
        // best[j][m]: the best strength of j subarrays chosen from the first m elements.
        long[][] best = new long[k + 1][n + 1];
        for (int j = 1; j <= k; j++) Arrays.fill(best[j], NEG);
        // totals[j][s]: the best total when subarray j starts at s and runs up to the current element.
        long[][] totals = new long[k + 1][n];
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            for (int j = 1; j <= Math.min(k, i + 1); j++) {
                long weight = (j % 2 == 1) ? (k - j + 1) : -(k - j + 1);
                long push = weight * x;
                long before = best[j - 1][i]; // the j - 1 subarrays before this one, all ended before x
                totals[j][i] = before + push;
                int first = i;
                for (int start = j - 1; start < i; start++) {
                    totals[j][start] += push;
                    if (totals[j][start] > totals[j][first]) first = start;
                }
                long endingHere = totals[j][first];
                long leaveOut = best[j][i];
                best[j][i + 1] = Math.max(leaveOut, endingHere);
            }
        }
        return best[k][n];
    }
}
