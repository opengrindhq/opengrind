import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

class Solution {
    public boolean escapeGhosts(int[][] ghosts, int[] target) {
        Set<List<Integer>> starts = new HashSet<>();
        for (int[] ghost : ghosts) starts.add(List.of(ghost[0], ghost[1]));
        List<Integer> start = List.of(0, 0);
        List<List<Integer>> ring = new ArrayList<>();  // the squares exactly `moves` moves from the target
        ring.add(List.of(target[0], target[1]));
        Set<List<Integer>> seen = new HashSet<>(ring);
        int moves = 0;
        while (true) {
            // Look for a ghost first: one on the same ring as you is as close as you are.
            for (List<Integer> square : ring) {
                if (starts.contains(square)) return false;
            }
            if (seen.contains(start)) return true;
            List<List<Integer>> nextRing = new ArrayList<>();
            for (List<Integer> square : ring) {
                int x = square.get(0), y = square.get(1);
                int[][] around = {{x + 1, y}, {x - 1, y}, {x, y + 1}, {x, y - 1}};
                for (int[] a : around) {
                    List<Integer> next = List.of(a[0], a[1]);
                    if (seen.add(next)) nextRing.add(next);
                }
            }
            ring = nextRing;
            moves++;
        }
    }
}
