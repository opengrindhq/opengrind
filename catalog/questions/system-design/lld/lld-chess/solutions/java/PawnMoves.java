import java.util.ArrayList;
import java.util.List;

/** Forward onto an empty square, two from the starting rank, and diagonally forward only to capture. */
class PawnMoves extends Movement {
    @Override
    List<Integer> attacks(Board board, int sq, char color) {
        int dr = color == 'w' ? 1 : -1;
        List<Integer> out = new ArrayList<>();
        for (int df : new int[] {-1, 1}) {
            int t = step(sq, dr, df);
            if (t != -1) {
                out.add(t);
            }
        }
        return out;
    }

    @Override
    List<Integer> moves(Board board, int sq, char color) {
        int dr = color == 'w' ? 1 : -1;
        List<Integer> out = new ArrayList<>();
        for (int t : attacks(board, sq, color)) {
            if (board.at(t) != null && board.at(t).color() != color) {
                out.add(t);
            }
        }
        int one = step(sq, dr, 0);
        if (one != -1 && board.at(one) == null) {
            out.add(one);
            int two = step(one, dr, 0);
            if (sq / 8 == (color == 'w' ? 1 : 6) && board.at(two) == null) {
                out.add(two);
            }
        }
        return out;
    }
}
