class Solution {
    public long maxSubarrays(int n, int[][] conflictingPairs) {
        int p = conflictingPairs.length;
        // A pair becomes active at its larger number and blocks every start up to its smaller number.
        List<List<int[]>> byRight = new ArrayList<>();
        for (int r = 0; r <= n; r++) byRight.add(new ArrayList<>());
        for (int i = 0; i < p; i++) {
            int a = conflictingPairs[i][0], b = conflictingPairs[i][1];
            byRight.get(Math.max(a, b)).add(new int[]{Math.min(a, b), i});
        }
        int top = 0, second = 0, owner = -1;
        long base = 0;
        long[] gain = new long[p];
        for (int r = 1; r <= n; r++) {
            for (int[] item : byRight.get(r)) {
                int low = item[0], idx = item[1];
                if (low > top) {
                    second = top;
                    top = low;
                    owner = idx;
                } else if (low > second) {
                    second = low;
                }
            }
            // Starts 1 to top are blocked for this end, so r - top starts are open.
            int openStarts = r - top;
            base += openStarts;
            // Starts second + 1 to top are blocked by the owner alone, so dropping it opens them.
            int freed = top - second;
            if (owner >= 0) gain[owner] += freed;
        }
        long best = 0;
        for (long g : gain) best = Math.max(best, g);
        return base + best;
    }
}
