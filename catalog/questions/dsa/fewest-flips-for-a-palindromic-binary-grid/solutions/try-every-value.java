import java.util.ArrayList;
import java.util.List;

class Solution {
    private static final int INF = 1000000000;
    private List<int[]> groups;

    public int minFlips(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        // Each group is the cells tied together by the row and column mirrors. Visit one cell per group.
        groups = new ArrayList<>();
        for (int i = 0; i < (m + 1) / 2; i++) {
            int mirrorRow = m - 1 - i;
            int[] rows = (mirrorRow == i) ? new int[] {i} : new int[] {i, mirrorRow};
            for (int j = 0; j < (n + 1) / 2; j++) {
                int mirrorCol = n - 1 - j;
                int[] cols = (mirrorCol == j) ? new int[] {j} : new int[] {j, mirrorCol};
                int size = rows.length * cols.length;
                int ones = 0;
                for (int r : rows) {
                    for (int c : cols) {
                        ones += grid[r][c];
                    }
                }
                int zeros = size - ones;
                groups.add(new int[] {size, ones, zeros});
            }
        }
        return fewest(0, 0);
    }

    // Fewest flips for group g and the groups after it, when the groups before it hold `total` 1s.
    private int fewest(int g, int total) {
        if (g == groups.size()) {
            return total % 4 == 0 ? 0 : INF;
        }
        int size = groups.get(g)[0], ones = groups.get(g)[1], zeros = groups.get(g)[2];
        int best = INF;
        for (int value = 0; value < 2; value++) {
            // Setting the group to 0 flips its ones; setting it to 1 flips its zeros.
            int cost = value == 0 ? ones : zeros;
            int withGroup = total + size * value;
            int after = fewest(g + 1, withGroup);
            int flips = after == INF ? INF : cost + after;
            best = Math.min(best, flips);
        }
        return best;
    }
}
