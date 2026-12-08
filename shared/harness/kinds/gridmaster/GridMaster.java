/**
 * A hidden grid of costs (0 is a wall). canMove, move (returns the cost of the cell moved to, or -1 and
 * stays put when it is a wall or off the grid) and isTarget; the direction is 'U', 'D', 'L' or 'R'.
 */
class GridMaster {
    private final int[][] grid;
    private int row, col;
    private final int targetRow, targetCol;
    private final long limit;
    private long calls;
    // The first call past the limit: it fails the test even if the code catches it.
    private RuntimeException overrun;

    private void count(String name) {
        if (limit >= 0 && ++calls > limit) {
            RuntimeException e = new IllegalStateException("called " + name + " more than " + limit + " times");
            if (overrun == null) overrun = e;
            throw e;
        }
    }

    GridMaster(int[][] grid, int[] start, int[] target, long limit) {
        this.grid = grid;
        this.row = start[0];
        this.col = start[1];
        this.targetRow = target[0];
        this.targetCol = target[1];
        this.limit = limit;
    }

    /** The cell a move would reach, or null. */
    private int[] next(char direction) {
        int dr = 0, dc = 0;
        switch (direction) {
            case 'U': dr = -1; break;
            case 'D': dr = 1; break;
            case 'L': dc = -1; break;
            case 'R': dc = 1; break;
            default: throw new IllegalArgumentException("direction '" + direction + "' is not one of U, D, L, R");
        }
        int r = row + dr, c = col + dc;
        boolean open = r >= 0 && r < grid.length && c >= 0 && c < grid[r].length && grid[r][c] > 0;
        return open ? new int[] {r, c} : null;
    }

    public boolean canMove(char direction) {
        count("canMove");
        return next(direction) != null;
    }

    public int move(char direction) {
        count("move");
        int[] to = next(direction);
        if (to == null) return -1;
        row = to[0];
        col = to[1];
        return grid[row][col];
    }

    public boolean isTarget() {
        count("isTarget");
        return row == targetRow && col == targetCol;
    }
}
