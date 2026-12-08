import java.util.List;

/** The class the tests call. It only passes calls along to the game. */
class Minesweeper {
    private final Game game;

    public Minesweeper(int rows, int cols, List<List<Integer>> mines) {
        game = new Game(new Board(rows, cols, mines));
    }

    public int reveal(int row, int col) {
        return game.reveal(row, col);
    }

    public String cellAt(int row, int col) {
        return game.cellAt(row, col);
    }

    public String state() {
        return game.state();
    }

    public int safeLeft() {
        return game.safeLeft();
    }

    public int mineCount() {
        return game.mineCount();
    }

    public boolean flag(int row, int col) {
        return game.flag(row, col);
    }

    public boolean unflag(int row, int col) {
        return game.unflag(row, col);
    }

    public int flagsLeft() {
        return game.flagsLeft();
    }

    public int chord(int row, int col) {
        return game.chord(row, col);
    }

    public void safeStart(boolean on) {
        game.setSafeStart(on);
    }
}
