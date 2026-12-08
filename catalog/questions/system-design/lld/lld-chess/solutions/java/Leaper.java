import java.util.ArrayList;
import java.util.List;

/** King and knight: a fixed set of jumps, whatever lies between. */
class Leaper extends Movement {
    private final int[][] offsets;

    Leaper(int[][] offsets) {
        this.offsets = offsets;
    }

    @Override
    List<Integer> attacks(Board board, int sq, char color) {
        List<Integer> out = new ArrayList<>();
        for (int[] d : offsets) {
            int t = step(sq, d[0], d[1]);
            if (t != -1) {
                out.add(t);
            }
        }
        return out;
    }
}
