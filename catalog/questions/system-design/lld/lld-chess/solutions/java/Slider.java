import java.util.ArrayList;
import java.util.List;

/** Rook, bishop and queen: any distance along a direction, stopping at the first piece. */
class Slider extends Movement {
    private final int[][] directions;

    Slider(int[][] directions) {
        this.directions = directions;
    }

    @Override
    List<Integer> attacks(Board board, int sq, char color) {
        List<Integer> out = new ArrayList<>();
        for (int[] d : directions) {
            int t = step(sq, d[0], d[1]);
            while (t != -1) {
                out.add(t);
                if (board.at(t) != null) {
                    break;
                }
                t = step(t, d[0], d[1]);
            }
        }
        return out;
    }
}
