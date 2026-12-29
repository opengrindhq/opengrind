class Solution {
    public int minimizeTheDifference(List<List<Integer>> mat, int target) {
        final int maxTotal = 4900; // 70 rows, each adding at most 70
        // reachable[t] is set when some choice of one number per row adds up to exactly t.
        boolean[] reachable = new boolean[maxTotal + 1];
        reachable[0] = true;
        for (List<Integer> row : mat) {
            boolean[] nextReachable = new boolean[maxTotal + 1];
            for (int value : row) {
                for (int total = 0; total + value <= maxTotal; total++) {
                    if (reachable[total]) {
                        nextReachable[total + value] = true;
                    }
                }
            }
            reachable = nextReachable;
        }
        int best = Integer.MAX_VALUE;
        for (int total = 0; total <= maxTotal; total++) {
            if (reachable[total]) {
                int gap = Math.abs(target - total);
                best = Math.min(best, gap);
            }
        }
        return best;
    }
}
