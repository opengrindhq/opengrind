class Solution {
    public long scoreDifference(int[] stones) {
        int n = stones.length;
        long[] prefix = new long[n];
        long total = 0;
        for (int i = 0; i < n; i++) {
            total += stones[i];
            prefix[i] = total;
        }
        // lead[last]: how far ahead the player to move finishes when stones 0..last are already one merged stone.
        long[] lead = new long[n];
        for (int last = n - 2; last >= 0; last--) {
            int nearest = last + 1;
            int k = n - 1;
            long best = prefix[k]; // take everything: the other player has no move left
            while (k > nearest) {
                k--;
                long worth = prefix[k] - lead[k];
                best = Math.max(best, worth);
            }
            lead[last] = best;
        }
        return lead[0];
    }
}
