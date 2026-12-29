class Solution {
    private static final long NONE = -(1L << 62);  // a pick that isn't possible

    public long maxScore(int[] points, int m) {
        int n = points.length;
        long top = 0;
        for (int p : points) top = Math.max(top, p);
        long lo = 0, hi = (long) m * top / n + 1;  // the lowest score never beats the average
        while (hi - lo > 1) {
            long mid = (lo + hi) / 2;
            if (fits(points, m, mid)) lo = mid;
            else hi = mid;
        }
        return lo;
    }

    private boolean fits(int[] points, int m, long target) {
        int n = points.length;
        long cap = (long) m + 1;  // a cell needing more than m landings can never get them
        // landings each cell needs, then what the straight walk leaves short before the end and from it on
        long[] need = new long[n], shortBefore = new long[n], shortAfter = new long[n];
        for (int i = 0; i < n; i++) {
            need[i] = Math.min(cap, (target + points[i] - 1) / points[i]);
            shortBefore[i] = need[i] > 1 ? need[i] - 1 : 0;
            shortAfter[i] = need[i] > 2 ? need[i] - 2 : 0;
        }
        shortAfter[n - 1] = shortBefore[n - 1];
        // the heaviest pick with no two neighbours, on cells i to n - 1, with cell i skipped or taken
        long[] rightSkip = new long[n + 1], rightTake = new long[n + 1];
        rightTake[n] = NONE;
        for (int i = n - 1; i >= 0; i--) {
            rightSkip[i] = Math.max(rightSkip[i + 1], rightTake[i + 1]);
            rightTake[i] = shortAfter[i] + rightSkip[i + 1];
        }
        // the same for cells 0 to end - 1, with cell end - 1 skipped or taken
        long leftSkip = 0, leftTake = NONE;
        for (int end = 0; end < n; end++) {
            long straight = 2L * n - 1 - end;
            // neighbours end - 1 and end are never both taken
            long noneTaken = leftSkip + rightSkip[end];
            long leftTaken = leftTake + rightSkip[end];
            long rightTaken = leftSkip + rightTake[end];
            long bounces = Math.max(noneTaken, Math.max(leftTaken, rightTaken));
            long moves = straight + 2 * bounces;
            if (moves <= m) return true;
            long nextSkip = Math.max(leftSkip, leftTake);
            long own = shortBefore[end];  // the cell at the end joins the left side
            long nextTake = leftSkip + own;
            leftSkip = nextSkip;
            leftTake = nextTake;
        }
        return false;
    }
}
