class Solution {
    public long mostPoints(int[][] questions) {
        int n = questions.length;
        // best[i] is the most points that can still be earned from question i onward.
        long[] best = new long[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            long points = questions[i][0];
            int brainpower = questions[i][1];
            long skip = best[i + 1];
            // Solving question i blocks the next brainpower questions, so land is the first one still open.
            int land = Math.min(n, i + brainpower + 1);
            long rest = best[land];
            long solve = points + rest;
            best[i] = Math.max(skip, solve);
        }
        return best[0];
    }
}
