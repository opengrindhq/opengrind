class Solution {
    public int minFlips(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        final int INF = 1000000000;
        // cheapest[r]: fewest flips so far, when the 1s counted so far leave remainder r modulo 4.
        int[] cheapest = {0, INF, INF, INF};
        for (int i = 0; i < (m + 1) / 2; i++) {
            int[] rows = (m - 1 - i == i) ? new int[] {i} : new int[] {i, m - 1 - i};
            for (int j = 0; j < (n + 1) / 2; j++) {
                int[] cols = (n - 1 - j == j) ? new int[] {j} : new int[] {j, n - 1 - j};
                int size = rows.length * cols.length;
                int ones = 0;
                for (int r : rows) {
                    for (int c : cols) {
                        ones += grid[r][c];
                    }
                }
                // Setting the group to 0 flips its ones; setting it to 1 flips its zeros.
                int[] costs = {ones, size - ones};
                int[] nxt = {INF, INF, INF, INF};
                for (int r = 0; r < 4; r++) {
                    if (cheapest[r] >= INF) {
                        continue;
                    }
                    for (int value = 0; value < 2; value++) {
                        int t = (r + size * value) % 4;
                        nxt[t] = Math.min(nxt[t], cheapest[r] + costs[value]);
                    }
                }
                cheapest = nxt;
            }
        }
        return cheapest[0];
    }
}
