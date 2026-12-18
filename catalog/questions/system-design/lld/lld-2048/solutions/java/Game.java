import java.util.List;

/** One game: the board, the merge rule, the target and the points so far. */
class Game {
    private final Board board;
    private final MergeRule rule = new Doubling();
    private final int target;
    private int total = 0;

    Game(int size, int target) {
        this.board = new Board(size >= 2 && size <= 8 ? size : 4);
        this.target = target >= 4 ? target : 2048;
    }

    boolean setTile(int row, int col, int value) {
        if (!board.inRange(row, col) || (value != 0 && !rule.isTile(value))) {
            return false;
        }
        board.set(row, col, value);
        return true;
    }

    int tile(int row, int col) {
        return board.get(row, col);
    }

    List<Integer> rowValues(int row) {
        return board.row(row);
    }

    int slide(String direction) {
        Direction d = Direction.parse(direction);
        if (d == null) {
            return -1;
        }
        int gain = board.slide(d, rule);
        if (gain > 0) {
            total += gain;
        }
        return gain;
    }

    int move(String direction, int pick, int value) {
        Direction d = Direction.parse(direction);
        if (d == null || pick < 0 || (value != 2 && value != 4)) {
            return -1;
        }
        int gain = board.slide(d, rule);
        if (gain < 0) {
            return -1;
        }
        total += gain;
        board.place(pick, value);
        return gain;
    }

    int score() {
        return total;
    }

    String status() {
        if (board.maxTile() >= target) {
            return "won";
        }
        return board.hasMove(rule) ? "playing" : "lost";
    }

    int bestTile() {
        return board.maxTile();
    }
}
