class Solution {
    public int minSideJumps(int[] obstacles) {
        int inf = obstacles.length + 1; // more than any real answer, so it never wins
        // jumps[lane]: fewest side jumps to stand in lane + 1 at the current point.
        int[] jumps = {1, 0, 1};
        for (int point = 1; point < obstacles.length; point++) {
            int blocked = obstacles[point] - 1; // -1 when the point is clear
            if (blocked >= 0) jumps[blocked] = inf;
            int best = Math.min(jumps[0], Math.min(jumps[1], jumps[2]));
            for (int lane = 0; lane < 3; lane++) {
                if (lane != blocked && best + 1 < jumps[lane]) jumps[lane] = best + 1;
            }
        }
        int fewest = Math.min(jumps[0], Math.min(jumps[1], jumps[2]));
        return fewest;
    }
}
