/** One game at a time: whose turn it is, whether a move is allowed, and how the game stands. */
class Game {
    static final String PLAYING = "playing";
    static final String DRAW = "draw";
    static final int MAX_SIZE = 10;

    private Board board = new Board(3);
    private int line = 3;
    private String mover = "X";
    private String result = PLAYING;
    private WinRule rule = new StandardRule();

    boolean play(int row, int col) {
        if (!result.equals(PLAYING) || !board.inside(row, col) || !board.markAt(row, col).isEmpty()) {
            return false;
        }
        board.place(row, col, mover);
        String opponent = other(mover);
        String winner = rule.winner(board, row, col, line, opponent);
        if (!winner.isEmpty()) {
            result = winner;
        } else if (board.isFull()) {
            result = DRAW;
        }
        mover = opponent;
        return true;
    }

    String status() {
        return result;
    }

    String turn() {
        return result.equals(PLAYING) ? mover : "";
    }

    String cell(int row, int col) {
        return board.inside(row, col) ? board.markAt(row, col) : "";
    }

    boolean start(int size, int line) {
        if (size < 3 || size > MAX_SIZE || line < 3 || line > size) {
            return false;
        }
        board = new Board(size);
        this.line = line;
        mover = "X";
        result = PLAYING;
        return true;
    }

    boolean setRule(String name) {
        WinRule next = "standard".equals(name) ? new StandardRule() : "misere".equals(name) ? new MisereRule() : null;
        if (next == null || !board.isEmpty()) {
            return false;
        }
        rule = next;
        return true;
    }

    private static String other(String mark) {
        return mark.equals("X") ? "O" : "X";
    }
}
