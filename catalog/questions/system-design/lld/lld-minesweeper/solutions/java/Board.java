import java.util.ArrayList;
import java.util.List;

/** The grid of cells, who their neighbours are, and every cell's number. */
class Board {
    final int rows;
    final int cols;
    final int mineCount;
    private final Cell[][] cells;

    Board(int rows, int cols, List<List<Integer>> mines) {
        boolean sized = rows >= 1 && cols >= 1;
        this.rows = sized ? rows : 0;
        this.cols = sized ? cols : 0;
        cells = new Cell[this.rows][this.cols];
        for (int r = 0; r < this.rows; r++) {
            for (int c = 0; c < this.cols; c++) {
                cells[r][c] = new Cell();
            }
        }
        int count = 0;
        for (List<Integer> pair : mines) {
            if (pair.size() != 2) {
                continue;
            }
            int r = pair.get(0);
            int c = pair.get(1);
            if (contains(r, c) && !cells[r][c].mine) {
                cells[r][c].mine = true;
                count++;
            }
        }
        mineCount = count;
        countAdjacent();
    }

    boolean contains(int row, int col) {
        return row >= 0 && row < rows && col >= 0 && col < cols;
    }

    Cell cell(int row, int col) {
        return cells[row][col];
    }

    /** The cells around this one, row by row and left to right. */
    List<int[]> neighbours(int row, int col) {
        List<int[]> result = new ArrayList<>();
        for (int r = row - 1; r <= row + 1; r++) {
            for (int c = col - 1; c <= col + 1; c++) {
                if ((r != row || c != col) && contains(r, c)) {
                    result.add(new int[] {r, c});
                }
            }
        }
        return result;
    }

    /** Moves the mine on this cell to the first cell that has none and is not this one. */
    void moveMine(int row, int col) {
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                Cell target = cells[r][c];
                if (!target.mine && !(r == row && c == col)) {
                    target.mine = true;
                    cells[row][col].mine = false;
                    countAdjacent();
                    return;
                }
            }
        }
    }

    private void countAdjacent() {
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                int n = 0;
                for (int[] at : neighbours(r, c)) {
                    if (cells[at[0]][at[1]].mine) {
                        n++;
                    }
                }
                cells[r][c].adjacent = n;
            }
        }
    }
}
