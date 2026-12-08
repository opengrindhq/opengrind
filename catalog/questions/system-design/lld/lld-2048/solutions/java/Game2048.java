import java.util.List;

/** The class the tests call. It only passes calls along to the game. */
class Game2048 {
    private final Game game;

    public Game2048(int size, int target) {
        game = new Game(size, target);
    }

    public boolean setTile(int row, int col, int value) {
        return game.setTile(row, col, value);
    }

    public int tile(int row, int col) {
        return game.tile(row, col);
    }

    public List<Integer> rowValues(int row) {
        return game.rowValues(row);
    }

    public int slide(String direction) {
        return game.slide(direction);
    }

    public int move(String direction, int pick, int value) {
        return game.move(direction, pick, value);
    }

    public int score() {
        return game.score();
    }

    public String status() {
        return game.status();
    }

    public int bestTile() {
        return game.bestTile();
    }
}
