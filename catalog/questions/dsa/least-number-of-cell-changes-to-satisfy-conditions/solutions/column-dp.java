import java.util.Arrays;

class Solution {
    public int minimumOperations(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        // changes[j][v]: how many cells of column j must change to make it all v.
        int[][] changes = new int[cols][10];
        for (int[] column : changes) Arrays.fill(column, rows);
        for (int[] row : grid) {
            for (int col = 0; col < cols; col++) changes[col][row[col]]--;
        }
        // best[v]: fewest changes for the columns so far, when the latest column is all v.
        int[] best = changes[0];
        for (int j = 1; j < cols; j++) {
            int cheapest = 0;
            for (int v = 1; v < 10; v++) {
                if (best[v] < best[cheapest]) cheapest = v;
            }
            int runnerUp = cheapest == 0 ? 1 : 0;
            for (int v = 0; v < 10; v++) {
                if (v != cheapest && best[v] < best[runnerUp]) runnerUp = v;
            }
            int[] next = new int[10];
            for (int v = 0; v < 10; v++) {
                int other = v == cheapest ? runnerUp : cheapest;
                next[v] = changes[j][v] + best[other];
            }
            best = next;
        }
        int last = 0;
        for (int v = 1; v < 10; v++) {
            if (best[v] < best[last]) last = v;
        }
        return best[last];
    }
}
