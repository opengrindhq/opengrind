import java.util.ArrayList;
import java.util.List;

/** The grid of numbers. It reads its lines in the order a direction asks and counts its empty cells. */
class Board {
    private final int size;
    private final int[][] cells;
    private final LineSlider slider = new LineSlider();

    Board(int size) {
        this.size = size;
        this.cells = new int[size][size];
    }

    boolean inRange(int row, int col) {
        return row >= 0 && row < size && col >= 0 && col < size;
    }

    int get(int row, int col) {
        return inRange(row, col) ? cells[row][col] : 0;
    }

    void set(int row, int col, int value) {
        cells[row][col] = value;
    }

    List<Integer> row(int row) {
        List<Integer> values = new ArrayList<>();
        if (row >= 0 && row < size) {
            for (int col = 0; col < size; col++) {
                values.add(cells[row][col]);
            }
        }
        return values;
    }

    /** Slides every line toward the edge. Returns the points gained, or -1 if no cell changed. */
    int slide(Direction direction, MergeRule rule) {
        int gain = 0;
        boolean moved = false;
        for (int line = 0; line < size; line++) {
            List<Integer> values = new ArrayList<>();
            for (int pos = 0; pos < size; pos++) {
                int[] at = direction.at(size, line, pos);
                values.add(cells[at[0]][at[1]]);
            }
            SlideResult result = slider.slide(values, rule);
            for (int pos = 0; pos < size; pos++) {
                int[] at = direction.at(size, line, pos);
                int value = result.values.get(pos);
                if (cells[at[0]][at[1]] != value) {
                    moved = true;
                    cells[at[0]][at[1]] = value;
                }
            }
            gain += result.gain;
        }
        return moved ? gain : -1;
    }

    /** Puts a tile on the empty cell numbered pick modulo the count, in reading order. */
    void place(int pick, int value) {
        int empty = emptyCount();
        if (empty == 0) {
            return;
        }
        int wanted = pick % empty;
        for (int row = 0; row < size; row++) {
            for (int col = 0; col < size; col++) {
                if (cells[row][col] == 0) {
                    if (wanted == 0) {
                        cells[row][col] = value;
                        return;
                    }
                    wanted--;
                }
            }
        }
    }

    int emptyCount() {
        int count = 0;
        for (int[] line : cells) {
            for (int value : line) {
                if (value == 0) {
                    count++;
                }
            }
        }
        return count;
    }

    int maxTile() {
        int best = 0;
        for (int[] line : cells) {
            for (int value : line) {
                best = Math.max(best, value);
            }
        }
        return best;
    }

    /** True if a cell is empty or two neighbours would merge under the rule. */
    boolean hasMove(MergeRule rule) {
        for (int row = 0; row < size; row++) {
            for (int col = 0; col < size; col++) {
                int value = cells[row][col];
                if (value == 0) {
                    return true;
                }
                if (col + 1 < size && rule.merges(value, cells[row][col + 1])) {
                    return true;
                }
                if (row + 1 < size && rule.merges(value, cells[row + 1][col])) {
                    return true;
                }
            }
        }
        return false;
    }
}
