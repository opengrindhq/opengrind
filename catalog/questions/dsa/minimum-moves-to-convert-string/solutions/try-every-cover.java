class Solution {
    public int minimumMoves(String s) {
        int result = fewest(s);
        return result;
    }

    // Fewest moves that turn every cell of `row` into O.
    private int fewest(String row) {
        int n = row.length();
        int x = row.indexOf('X');
        if (x == -1) return 0;
        int best = n;
        // Every move that covers the first X and stays inside the string.
        for (int start = Math.max(0, x - 2); start <= Math.min(x, n - 3); start++) {
            String painted = row.substring(0, start) + "OOO" + row.substring(start + 3);
            int after = fewest(painted); // moves still needed after this one
            int count = after + 1;
            best = Math.min(best, count);
        }
        return best;
    }
}
