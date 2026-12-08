import java.util.List;

/** One game: the board, the falling piece, the bag, and every input it was given, in order. */
class Game {
    private final Board board;
    private final PieceBag bag;
    private final long seed;
    private String state = "playing";
    private int cleared = 0;
    private final StringBuilder log = new StringBuilder();
    private Piece piece;

    Game(int width, int height, long seed) {
        board = new Board(width, height);
        bag = new PieceBag(seed);
        this.seed = seed;
        spawn();
    }

    private void spawn() {
        Shape shape = Shape.of(bag.take());
        Piece next = new Piece(shape, 0, 0, (board.width() - shape.size()) / 2);
        if (board.fits(next.cells())) {
            piece = next;
        } else {
            piece = null;
            state = "over";
        }
    }

    /** Logs an input made while the game is being played, whatever its answer turns out to be. */
    private boolean accept(char letter) {
        if (!state.equals("playing")) {
            return false;
        }
        log.append(letter);
        return true;
    }

    boolean left() {
        return accept('L') && place(piece.moved(0, -1));
    }

    boolean right() {
        return accept('R') && place(piece.moved(0, 1));
    }

    boolean rotate() {
        return accept('C') && place(piece.turned());
    }

    boolean down() {
        if (!accept('D')) {
            return false;
        }
        if (place(piece.moved(1, 0))) {
            return true;
        }
        lock();
        return false;
    }

    int drop() {
        if (!accept('H')) {
            return -1;
        }
        while (place(piece.moved(1, 0))) {
            // keep falling
        }
        return lock();
    }

    /** Plays one logged input again: replay goes through the same calls as a player. */
    void press(char letter) {
        switch (letter) {
            case 'L' -> left();
            case 'R' -> right();
            case 'C' -> rotate();
            case 'D' -> down();
            default -> drop();
        }
    }

    private boolean place(Piece candidate) {
        if (!board.fits(candidate.cells())) {
            return false;
        }
        piece = candidate;
        return true;
    }

    private int lock() {
        board.settle(piece.cells(), piece.shape().letter());
        int rows = board.clearFullRows();
        cleared += rows;
        spawn();
        return rows;
    }

    String row(int r) {
        return board.rowText(r, piece != null ? piece.cells() : List.of());
    }

    int lines() {
        return cleared;
    }

    String status() {
        return state;
    }

    String current() {
        return piece != null ? String.valueOf(piece.shape().letter()) : "";
    }

    String nextPiece() {
        return state.equals("over") ? "" : String.valueOf(bag.peek());
    }

    boolean pause() {
        if (!state.equals("playing")) {
            return false;
        }
        state = "paused";
        return true;
    }

    boolean resume() {
        if (!state.equals("paused")) {
            return false;
        }
        state = "playing";
        return true;
    }

    Recording recording() {
        return new Recording(board.width(), board.height(), seed, log.toString());
    }
}
