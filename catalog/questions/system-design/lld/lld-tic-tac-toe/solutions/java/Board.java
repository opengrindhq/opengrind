import java.util.Arrays;

/** A square grid of cells, each empty or holding one player's mark. */
class Board {
    /** Across, down, and the two diagonals. */
    private static final int[][] DIRECTIONS = {{0, 1}, {1, 0}, {1, 1}, {1, -1}};

    final int size;
    private final String[][] cells;
    private int filled = 0;

    Board(int size) {
        this.size = size;
        cells = new String[size][size];
        for (String[] row : cells) {
            Arrays.fill(row, "");
        }
    }

    boolean inside(int row, int col) {
        return row >= 0 && row < size && col >= 0 && col < size;
    }

    String markAt(int row, int col) {
        return cells[row][col];
    }

    void place(int row, int col, String mark) {
        cells[row][col] = mark;
        filled++;
    }

    boolean isFull() {
        return filled == size * size;
    }

    boolean isEmpty() {
        return filled == 0;
    }

    /** The longest straight run of this cell's mark that passes through the cell. */
    int longestRun(int row, int col) {
        String mark = cells[row][col];
        int best = 0;
        for (int[] d : DIRECTIONS) {
            int run = 1 + count(row, col, d[0], d[1], mark) + count(row, col, -d[0], -d[1], mark);
            best = Math.max(best, run);
        }
        return best;
    }

    private int count(int row, int col, int dr, int dc, String mark) {
        int steps = 0;
        int r = row + dr;
        int c = col + dc;
        while (inside(r, c) && cells[r][c].equals(mark)) {
            steps++;
            r += dr;
            c += dc;
        }
        return steps;
    }
}
