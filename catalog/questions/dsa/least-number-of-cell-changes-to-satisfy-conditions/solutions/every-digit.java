import java.util.Arrays;

class Solution {
    private int rows, cols;
    private int[][] changes;

    public int minimumOperations(int[][] grid) {
        rows = grid.length;
        cols = grid[0].length;
        // changes[j][v]: how many cells of column j must change to make it all v.
        changes = new int[cols][10];
        for (int[] column : changes) Arrays.fill(column, rows);
        for (int[] row : grid) {
            for (int col = 0; col < cols; col++) changes[col][row[col]]--;
        }
        return fewestFrom(0, -1);
    }

    private int fewestFrom(int j, int before) {
        if (j == cols) return 0;
        int fewest = rows * cols;
        for (int v = 0; v < 10; v++) {
            if (v != before) fewest = Math.min(fewest, changes[j][v] + fewestFrom(j + 1, v));
        }
        return fewest;
    }
}
