import java.util.ArrayDeque;
import java.util.Deque;

/** Opens a cell and, while a cell has no mine around it, the cells next to it, and so on. */
class Flood {
    int spread(Board board, int row, int col) {
        Cell start = board.cell(row, col);
        start.open = true;
        int opened = 1;
        Deque<int[]> pending = new ArrayDeque<>();
        if (start.adjacent == 0) {
            pending.push(new int[] {row, col});
        }
        while (!pending.isEmpty()) {
            int[] at = pending.pop();
            for (int[] next : board.neighbours(at[0], at[1])) {
                Cell cell = board.cell(next[0], next[1]);
                if (cell.open || cell.flagged) {
                    continue;
                }
                cell.open = true;
                opened++;
                if (cell.adjacent == 0) {
                    pending.push(next);
                }
            }
        }
        return opened;
    }
}
