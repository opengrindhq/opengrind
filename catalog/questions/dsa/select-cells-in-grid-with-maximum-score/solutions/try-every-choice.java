class Solution {
    private final List<Set<Integer>> choices = new ArrayList<>(); // each row's different values
    private final boolean[] used = new boolean[101];

    public int maxScore(int[][] grid) {
        for (int[] row : grid) {
            Set<Integer> different = new HashSet<>();
            for (int v : row) {
                different.add(v);
            }
            choices.add(different);
        }
        return pick(0, 0);
    }

    // The best final sum when the rows before r have added up to total.
    private int pick(int r, int total) {
        if (r == choices.size()) return total;
        int best = -1;
        for (int v : choices.get(r)) {
            if (!used[v]) {
                used[v] = true;
                best = Math.max(best, pick(r + 1, total + v));
                used[v] = false;
            }
        }
        if (best < 0) { // every value of this row is taken, so the row gives nothing
            best = pick(r + 1, total);
        }
        return best;
    }
}
