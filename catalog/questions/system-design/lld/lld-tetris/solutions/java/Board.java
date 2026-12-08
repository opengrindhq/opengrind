import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/** The grid of settled squares, row 0 at the top. It knows what fits and which rows are full, never what falls next. */
class Board {
    private static final char EMPTY = '.';

    private final int width;
    private final int height;
    private char[][] grid;

    Board(int width, int height) {
        this.width = width;
        this.height = height;
        grid = new char[height][];
        for (int r = 0; r < height; r++) {
            grid[r] = emptyRow();
        }
    }

    int width() {
        return width;
    }

    int height() {
        return height;
    }

    private char[] emptyRow() {
        char[] row = new char[width];
        Arrays.fill(row, EMPTY);
        return row;
    }

    boolean fits(List<int[]> cells) {
        for (int[] cell : cells) {
            int r = cell[0];
            int c = cell[1];
            if (r < 0 || r >= height || c < 0 || c >= width || grid[r][c] != EMPTY) {
                return false;
            }
        }
        return true;
    }

    void settle(List<int[]> cells, char letter) {
        for (int[] cell : cells) {
            grid[cell[0]][cell[1]] = letter;
        }
    }

    /** Removes every full row, moves the rows above down, and says how many were removed. */
    int clearFullRows() {
        List<char[]> kept = new ArrayList<>();
        for (char[] row : grid) {
            if (new String(row).indexOf(EMPTY) >= 0) {
                kept.add(row);
            }
        }
        int cleared = height - kept.size();
        char[][] next = new char[height][];
        for (int r = 0; r < cleared; r++) {
            next[r] = emptyRow();
        }
        for (int r = 0; r < kept.size(); r++) {
            next[cleared + r] = kept.get(r);
        }
        grid = next;
        return cleared;
    }

    String rowText(int r, List<int[]> falling) {
        if (r < 0 || r >= height) {
            return "";
        }
        char[] out = grid[r].clone();
        for (int[] cell : falling) {
            if (cell[0] == r) {
                out[cell[1]] = '*';
            }
        }
        return new String(out);
    }
}
