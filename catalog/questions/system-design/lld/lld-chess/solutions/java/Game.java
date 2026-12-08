import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Deque;
import java.util.List;

/** One game: the position now, the positions before it, and how the game stands. */
class Game {
    private Position position = Position.start(Board.standard(), 'w');
    private final Deque<Position> history = new ArrayDeque<>();
    private String result = "playing";

    private boolean live() {
        return result.equals("playing") || result.equals("check");
    }

    boolean move(String origin, String target) {
        if (!live()) {
            return false;
        }
        int a = Board.parse(origin);
        int b = Board.parse(target);
        for (Move m : position.legalMoves()) {
            if (m.origin() == a && m.target() == b) {
                history.push(position);
                position = position.after(m);
                result = position.status();
                return true;
            }
        }
        return false;
    }

    List<String> movesFrom(String square) {
        int sq = Board.parse(square);
        List<String> out = new ArrayList<>();
        if (!live() || sq == -1) {
            return out;
        }
        for (Move m : position.legalMoves()) {
            if (m.origin() == sq) {
                out.add(Board.squareName(m.target()));
            }
        }
        Collections.sort(out);
        return out;
    }

    String pieceAt(String square) {
        int sq = Board.parse(square);
        if (sq == -1 || position.board().at(sq) == null) {
            return "";
        }
        return position.board().at(sq).code();
    }

    String turn() {
        if (!live()) {
            return "";
        }
        return position.mover() == 'w' ? "white" : "black";
    }

    String status() {
        return result;
    }

    boolean setup(List<String> pieces, String toMove) {
        char mover = "white".equals(toMove) ? 'w' : "black".equals(toMove) ? 'b' : ' ';
        Board board = Board.read(pieces);
        if (mover == ' ' || board == null) {
            return false;
        }
        if (board.attacked(board.kingOf(Board.other(mover)), mover)) {
            return false;
        }
        position = Position.start(board, mover);
        history.clear();
        result = position.status();
        return true;
    }

    boolean agreeDraw() {
        if (!live()) {
            return false;
        }
        result = "draw";
        return true;
    }

    boolean undo() {
        if (history.isEmpty() || result.equals("draw")) {
            return false;
        }
        position = history.pop();
        result = position.status();
        return true;
    }
}
