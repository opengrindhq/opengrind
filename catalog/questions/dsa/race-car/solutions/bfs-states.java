import java.util.ArrayDeque;
import java.util.HashMap;
import java.util.Map;
import java.util.Queue;

class Solution {
    public int racecar(int target) {
        // Some shortest program stays within this limit, so the search can too, and it ends.
        int limit = 2 * target + 1;
        long width = 2L * limit + 1;
        // (position, speed), packed into one number -> instructions in the shortest program that gets there
        Map<Long, Integer> fewest = new HashMap<>();
        fewest.put(limit * width + 1 + limit, 0);
        Queue<int[]> queue = new ArrayDeque<>();
        queue.add(new int[] {0, 1, 0});
        while (!queue.isEmpty()) {
            int[] state = queue.poll();
            int pos = state[0], speed = state[1], steps = state[2];
            if (pos == target) return steps;
            int[][] moves = {
                {pos + speed, speed * 2}, // A
                {pos, speed > 0 ? -1 : 1}, // R
            };
            int after = steps + 1;
            for (int[] move : moves) {
                int p = move[0], s = move[1];
                if (Math.abs(p) > limit || Math.abs(s) > limit) continue;
                long key = (p + limit) * width + (s + limit);
                if (!fewest.containsKey(key)) {
                    fewest.put(key, after);
                    queue.add(new int[] {p, s, after});
                }
            }
        }
        return -1;
    }
}
