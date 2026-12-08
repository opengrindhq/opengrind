import java.util.List;

/** The rules of one game: what opening, flagging and chording do, and when it is won or lost. */
class Game {
    private final Board board;
    private final Flood flood = new Flood();
    private String status = "playing";
    private int remaining;
    private int flags = 0;
    private boolean started = false;
    private boolean safeStartOn = false;

    Game(Board board) {
        this.board = board;
        this.remaining = board.rows * board.cols - board.mineCount;
    }

    int reveal(int row, int col) {
        if (!status.equals("playing") || !board.contains(row, col)) {
            return 0;
        }
        Cell cell = board.cell(row, col);
        if (cell.open || cell.flagged) {
            return 0;
        }
        if (safeStartOn && !started && cell.mine) {
            board.moveMine(row, col);
        }
        started = true;
        if (cell.mine) {
            cell.open = true;
            status = "lost";
            return 1;
        }
        int opened = flood.spread(board, row, col);
        remaining -= opened;
        if (remaining == 0) {
            status = "won";
        }
        return opened;
    }

    boolean flag(int row, int col) {
        if (!status.equals("playing") || !board.contains(row, col)) {
            return false;
        }
        Cell cell = board.cell(row, col);
        if (cell.open || cell.flagged) {
            return false;
        }
        cell.flagged = true;
        flags++;
        return true;
    }

    boolean unflag(int row, int col) {
        if (!status.equals("playing") || !board.contains(row, col)) {
            return false;
        }
        Cell cell = board.cell(row, col);
        if (!cell.flagged) {
            return false;
        }
        cell.flagged = false;
        flags--;
        return true;
    }

    int chord(int row, int col) {
        if (!status.equals("playing") || !board.contains(row, col)) {
            return 0;
        }
        Cell cell = board.cell(row, col);
        if (!cell.open || cell.adjacent == 0) {
            return 0;
        }
        List<int[]> around = board.neighbours(row, col);
        int marked = 0;
        for (int[] at : around) {
            if (board.cell(at[0], at[1]).flagged) {
                marked++;
            }
        }
        if (marked != cell.adjacent) {
            return 0;
        }
        int opened = 0;
        for (int[] at : around) {
            if (!status.equals("playing")) {
                break;
            }
            opened += reveal(at[0], at[1]);
        }
        return opened;
    }

    String cellAt(int row, int col) {
        if (!board.contains(row, col)) {
            return "";
        }
        Cell cell = board.cell(row, col);
        if (cell.flagged) {
            return "F";
        }
        if (!cell.open) {
            return "#";
        }
        return cell.mine ? "*" : String.valueOf(cell.adjacent);
    }

    String state() {
        return status;
    }

    int safeLeft() {
        return remaining;
    }

    int mineCount() {
        return board.mineCount;
    }

    int flagsLeft() {
        return board.mineCount - flags;
    }

    void setSafeStart(boolean on) {
        safeStartOn = on;
    }
}
