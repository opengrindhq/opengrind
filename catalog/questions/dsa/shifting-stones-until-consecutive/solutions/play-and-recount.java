import java.util.ArrayList;
import java.util.Collections;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

class Solution {
    public int[] stoneMoves(int[] stones) {
        int n = stones.length;
        List<Integer> s = new ArrayList<>();
        for (int p : stones) s.add(p);
        Collections.sort(s);

        // Most moves: play the slow game twice, always lifting from the same end.
        int most = 0;
        for (String side : new String[] {"left", "right"}) {
            boolean left = side.equals("left");
            List<Integer> line = new ArrayList<>(s);
            int moves = 0;
            while (true) {
                List<Integer> stay = new ArrayList<>(left ? line.subList(1, n) : line.subList(0, n - 1));
                Set<Integer> taken = new HashSet<>(stay);
                List<Integer> free = new ArrayList<>();
                for (int spot = stay.get(0); spot < stay.get(n - 2); spot++) {
                    if (!taken.contains(spot)) free.add(spot);
                }
                if (free.isEmpty()) break;
                // The spot nearest the end we lifted from uses up only one free spot.
                int lands = left ? free.get(0) : free.get(free.size() - 1);
                line = stay;
                line.add(lands);
                Collections.sort(line);
                moves++;
            }
            most = Math.max(most, moves);
        }

        // Fewest moves: try the n spots that begin at each stone, counting the stones inside.
        int least = n;
        for (int start : s) {
            int end = start + n - 1;
            List<Integer> inside = new ArrayList<>();
            for (int p : s) {
                if (start <= p && p <= end) inside.add(p);
            }
            int needed = n - inside.size();
            if (needed == 1 && inside.get(inside.size() - 1) - inside.get(0) == n - 2) {
                needed = 2; // the only empty spot is at the end, where one stone alone can't land
            }
            least = Math.min(least, needed);
        }
        return new int[] {least, most};
    }
}
