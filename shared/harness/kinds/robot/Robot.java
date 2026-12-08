import java.util.*;

/**
 * A robot facing up on a hidden grid (1 is open, 0 is a wall): move (false when blocked), turnLeft,
 * turnRight, clean. The harness reads done(): whether it cleaned every cell it could reach.
 */
class Robot {
    private static final int[][] STEPS = {{-1, 0}, {0, 1}, {1, 0}, {0, -1}};
    private final int[][] grid;
    private final int startRow, startCol;
    private int row, col, facing;
    private final Set<String> cleaned = new HashSet<>();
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

    Robot(int[][] grid, int row, int col, long limit) {
        this.grid = grid;
        this.row = this.startRow = row;
        this.col = this.startCol = col;
        this.limit = limit;
        if (!open(row, col)) throw new IllegalArgumentException("the robot starts on a wall or off the grid");
    }

    private boolean open(int r, int c) { return r >= 0 && r < grid.length && c >= 0 && c < grid[r].length && grid[r][c] == 1; }

    public boolean move() {
        count("move");
        int r = row + STEPS[facing][0], c = col + STEPS[facing][1];
        if (!open(r, c)) return false;
        row = r;
        col = c;
        return true;
    }

    public void turnLeft() {
        count("turnLeft");
        facing = (facing + 3) % 4;
    }

    public void turnRight() {
        count("turnRight");
        facing = (facing + 1) % 4;
    }

    public void clean() {
        count("clean");
        cleaned.add(row + "," + col);
    }

    public boolean done() {
        Set<String> seen = new HashSet<>();
        seen.add(startRow + "," + startCol);
        Deque<int[]> stack = new ArrayDeque<>();
        stack.push(new int[] {startRow, startCol});
        while (!stack.isEmpty()) {
            int[] at = stack.pop();
            for (int[] step : STEPS) {
                int r = at[0] + step[0], c = at[1] + step[1];
                if (open(r, c) && seen.add(r + "," + c)) stack.push(new int[] {r, c});
            }
        }
        return cleaned.containsAll(seen);
    }
}
