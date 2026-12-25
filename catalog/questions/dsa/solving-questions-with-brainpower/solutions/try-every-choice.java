class Solution {
    public long mostPoints(int[][] questions) {
        return bestFrom(questions, 0);
    }

    // The most points that can still be earned from question i onward.
    private long bestFrom(int[][] questions, int i) {
        int n = questions.length;
        if (i >= n) return 0;
        long points = questions[i][0];
        int brainpower = questions[i][1];
        long skip = bestFrom(questions, i + 1);
        // Solving question i blocks the next brainpower questions, so land is the first one still open.
        int land = i + brainpower + 1;
        long rest = bestFrom(questions, land);
        long solve = points + rest;
        long best = Math.max(skip, solve);
        return best;
    }
}
