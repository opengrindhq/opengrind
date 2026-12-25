class Solution {
    public int maxValueOfCoins(int[][] piles, int k) {
        // best[j]: the most value from the piles seen so far, taking at most j coins
        int[] best = new int[k + 1];
        for (int[] pile : piles) {
            // prefix[t] is the value of the top t coins. Only k coins can ever be taken.
            int[] prefix = new int[Math.min(pile.length, k) + 1];
            for (int i = 0; i < prefix.length - 1; i++) {
                prefix[i + 1] = prefix[i] + pile[i];
            }
            int[] prev = best;
            best = prev.clone(); // taking none of this pile
            for (int j = 1; j <= k; j++) {
                for (int t = 1; t < prefix.length && t <= j; t++) {
                    int rest = j - t; // coins left for the piles before
                    int total = prev[rest] + prefix[t];
                    best[j] = Math.max(best[j], total);
                }
            }
        }
        return best[k];
    }
}
