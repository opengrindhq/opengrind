import java.util.ArrayList;
import java.util.List;

/** How one kind of piece moves, leaving out check and the moves that depend on the game's past. */
abstract class Movement {
    abstract List<Integer> attacks(Board board, int sq, char color);

    /** Every square it attacks, except one its own side holds. */
    List<Integer> moves(Board board, int sq, char color) {
        List<Integer> out = new ArrayList<>();
        for (int t : attacks(board, sq, color)) {
            if (board.at(t) == null || board.at(t).color() != color) {
                out.add(t);
            }
        }
        return out;
    }

    /** The square dr ranks and df files away, or -1 off the board. */
    static int step(int sq, int dr, int df) {
        int r = sq / 8 + dr;
        int f = sq % 8 + df;
        return r >= 0 && r < 8 && f >= 0 && f < 8 ? r * 8 + f : -1;
    }
}
