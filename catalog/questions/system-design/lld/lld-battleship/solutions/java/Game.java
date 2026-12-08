import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Owns a board for each player, and decides whose turn it is and which shots are allowed. */
class Game {
    static final List<String> PLAYERS = List.of("A", "B");

    private final Map<String, Board> boards = new LinkedHashMap<>();
    private boolean started = false;
    private String onTurn = null;
    private String victor = null;

    Game(int size) {
        for (String player : PLAYERS) {
            boards.put(player, new Board(size));
        }
    }

    static String other(String player) {
        return player.equals(PLAYERS.get(0)) ? PLAYERS.get(1) : PLAYERS.get(0);
    }

    boolean place(String player, Ship ship) {
        Board board = boards.get(player);
        return board != null && !started && board.place(ship);
    }

    int shipCount(String player) {
        Board board = boards.get(player);
        return board == null ? 0 : board.shipCount();
    }

    boolean start() {
        if (started) {
            return false;
        }
        for (Board board : boards.values()) {
            if (board.shipCount() == 0) {
                return false;
            }
        }
        started = true;
        onTurn = PLAYERS.get(0);
        return true;
    }

    /** miss, hit, sunk or win; null when the shot is not allowed. */
    String fire(String player, int row, int col) {
        if (!started || victor != null || !player.equals(onTurn)) {
            return null;
        }
        Board target = boards.get(other(player));
        String result = target.receive(new Cell(row, col));
        if (result == null) {
            return null;
        }
        if (target.remaining() == 0) {
            victor = player;
            onTurn = null;
            return "win";
        }
        onTurn = other(player);
        return result;
    }

    String turn() {
        return onTurn;
    }

    String winner() {
        return victor;
    }

    int remaining(String player) {
        Board board = boards.get(player);
        return board == null ? 0 : board.remaining();
    }

    List<String> view(String viewer, String owner) {
        if (!boards.containsKey(viewer) || !boards.containsKey(owner)) {
            return null;
        }
        return boards.get(owner).render(viewer.equals(owner));
    }
}
