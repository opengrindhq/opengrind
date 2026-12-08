class Solution {
    public int minSideJumps(int[] obstacles) {
        int inf = obstacles.length + 1;
        int[] jumps = {1, 0, 1};
        for (int i = 1; i < obstacles.length; i++) {
            int blocked = obstacles[i] - 1;
            if (blocked >= 0) jumps[blocked] = inf;
            int best = Math.min(jumps[0], Math.min(jumps[1], jumps[2]));
            for (int lane = 0; lane < 3; lane++) {
                if (lane != blocked) jumps[lane] = Math.min(jumps[lane], best + 1);
            }
        }
        return Math.min(jumps[0], Math.min(jumps[1], jumps[2]));
    }
}
