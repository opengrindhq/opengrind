class Solution {
    public int minimizeTheDifference(List<List<Integer>> mat, int target) {
        final int maxTotal = 4900; // 70 rows, each adding at most 70
        boolean[] reachable = new boolean[maxTotal + 1];
        reachable[0] = true;
        for (List<Integer> row : mat) {
            boolean[] next = new boolean[maxTotal + 1];
            for (int value : row) {
                for (int total = 0; total + value <= maxTotal; total++) {
                    if (reachable[total]) {
                        next[total + value] = true;
                    }
                }
            }
            reachable = next;
        }
        int best = Integer.MAX_VALUE;
        for (int total = 0; total <= maxTotal; total++) {
            if (reachable[total]) {
                best = Math.min(best, Math.abs(target - total));
            }
        }
        return best;
    }
}
