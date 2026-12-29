class Solution {
    public int countPaths(String[] grid) {
        int n = grid.length;
        final long MOD = 1000000007L;
        long[] below = new long[n];
        long answer = 0;
        for (int i = n - 1; i >= 0; i--) {
            long[] row = new long[n];
            for (int j = 0; j < n; j++) {
                if (grid[i].charAt(j) == '#') continue;
                long start = (i == n - 1) ? 1 : 0;
                long fromBelow = below[j];
                long fromLeft = j > 0 ? row[j - 1] : 0;
                long paths = (start + fromBelow + fromLeft) % MOD;
                if (j == n - 1) {
                    // Paths stop here: add them to the answer, and leave row[j] at 0 so none climb on.
                    answer = (answer + paths) % MOD;
                } else {
                    row[j] = paths;
                }
            }
            below = row;
        }
        return (int) answer;
    }
}
