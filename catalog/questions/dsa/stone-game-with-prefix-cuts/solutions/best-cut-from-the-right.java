class Solution {
    public long scoreDifference(int[] stones) {
        int n = stones.length;
        long[] prefix = new long[n];
        long total = 0;
        for (int i = 0; i < n; i++) {
            total += stones[i];
            prefix[i] = total;
        }
        long best = prefix[n - 1]; // take everything: the other player has no move left
        for (int k = n - 2; k >= 1; k--) {
            long theirs = best; // cut at k, and the best of the later cuts is the other player's
            long worth = prefix[k] - theirs;
            best = Math.max(best, worth);
        }
        return best;
    }
}
