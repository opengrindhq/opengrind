class Solution {
    public long scoreDifference(int[] stones) {
        int n = stones.length;
        long[] prefix = new long[n];
        long total = 0;
        for (int i = 0; i < n; i++) {
            total += stones[i];
            prefix[i] = total;
        }
        long best = prefix[n - 1];
        for (int i = n - 2; i >= 1; i--) {
            best = Math.max(best, prefix[i] - best);
        }
        return best;
    }
}
