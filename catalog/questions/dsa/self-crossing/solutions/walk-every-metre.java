import java.util.HashSet;
import java.util.Set;

class Solution {
    public boolean isSelfCrossing(int[] distance) {
        int[][] dirs = {{0, 1}, {-1, 0}, {0, -1}, {1, 0}};
        long x = 0, y = 0;
        Set<Long> seen = new HashSet<>();
        seen.add(key(x, y));
        for (int i = 0; i < distance.length; i++) {
            int dx = dirs[i % 4][0], dy = dirs[i % 4][1];
            for (int step = 0; step < distance[i]; step++) {
                x += dx;
                y += dy;
                // add says false when the point is there already.
                if (!seen.add(key(x, y))) return true;
            }
        }
        return false;
    }

    // One number for each point: y stays far below 2^31 on any walk short enough to finish.
    private long key(long x, long y) {
        return x * 4294967296L + y;
    }
}
