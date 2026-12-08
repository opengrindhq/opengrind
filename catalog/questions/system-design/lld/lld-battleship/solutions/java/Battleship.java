import java.util.ArrayList;
import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class Battleship {
    private final Game game;

    public Battleship(int size) {
        game = new Game(size);
    }

    public boolean placeShip(String player, String name, int length, int row, int col, boolean horizontal) {
        return game.place(player, Ship.line(name, length, row, col, horizontal));
    }

    public boolean placeShape(String player, String name, List<List<Integer>> cells) {
        Ship ship = Ship.ofPairs(name, cells);
        return ship != null && game.place(player, ship);
    }

    public int shipCount(String player) {
        return game.shipCount(player);
    }

    public boolean start() {
        return game.start();
    }

    public String fire(String player, int row, int col) {
        String result = game.fire(player, row, col);
        return result == null ? "" : result;
    }

    public String turn() {
        String player = game.turn();
        return player == null ? "" : player;
    }

    public String winner() {
        String player = game.winner();
        return player == null ? "" : player;
    }

    public int remaining(String player) {
        return game.remaining(player);
    }

    public List<String> view(String viewer, String owner) {
        List<String> rows = game.view(viewer, owner);
        return rows == null ? new ArrayList<>() : rows;
    }
}
