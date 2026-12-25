import java.util.*;

class Solution {
    public int[] survivedRobotsHealths(int[] positions, int[] healths, String directions) {
        int[] health = healths.clone();
        // Robots still on the line, in order of position. Neighbours can only meet when the left one moves right
        // and the right one moves left. The closest such pair always collides next.
        List<Integer> alive = new ArrayList<>();
        for (int i = 0; i < positions.length; i++) {
            alive.add(i);
        }
        alive.sort((a, b) -> Integer.compare(positions[a], positions[b]));
        while (true) {
            int[] best = null; // the smallest gap and where its pair stands
            for (int k = 0; k + 1 < alive.size(); k++) {
                int a = alive.get(k), b = alive.get(k + 1);
                if (directions.charAt(a) == 'R' && directions.charAt(b) == 'L') {
                    int gap = positions[b] - positions[a];
                    if (best == null || gap < best[0]) best = new int[] {gap, k};
                }
            }
            if (best == null) break;
            int k = best[1];
            int a = alive.get(k), b = alive.get(k + 1);
            int left = health[a], right = health[b];
            if (left < right) {
                health[a] = 0;
                health[b] = right - 1;
                alive.remove(k);
            } else if (left > right) {
                health[b] = 0;
                health[a] = left - 1;
                alive.remove(k + 1);
            } else {
                health[a] = 0;
                health[b] = 0;
                alive.remove(k + 1);
                alive.remove(k);
            }
        }
        return Arrays.stream(health).filter(h -> h > 0).toArray();
    }
}
