class Solution {
    // Best total from piles i onward, taking at most `left` coins.
    private int bestFrom(int[][] piles, int i, int left) {
        if (left == 0) {
            return 0;
        }
        int fits = Math.min(piles[i].length, left); // the most coins this pile can give
        int best = 0;
        int total = 0; // value of this pile's top t coins
        for (int t = 0; t <= fits; t++) {
            if (t > 0) {
                total += piles[i][t - 1];
            }
            int after = i + 1 < piles.length ? bestFrom(piles, i + 1, left - t) : 0;
            best = Math.max(best, total + after);
        }
        return best;
    }

    public int maxValueOfCoins(int[][] piles, int k) {
        int result = bestFrom(piles, 0, k);
        return result;
    }
}
