class Solution {
    public int furthestBuilding(int[] heights, int bricks, int ladders) {
        // most[j]: the most bricks left after the climbs so far, having used exactly j ladders. -1 means impossible.
        int[] most = new int[ladders + 1];
        Arrays.fill(most, -1);
        most[0] = bricks;
        for (int i = 0; i + 1 < heights.length; i++) {
            int climb = heights[i + 1] - heights[i];
            int[] nxt = new int[ladders + 1];
            Arrays.fill(nxt, -1);
            boolean alive = false;
            for (int used = 0; used <= ladders; used++) {
                int left = most[used];
                if (left < 0) continue;
                if (climb <= 0) {
                    nxt[used] = Math.max(nxt[used], left);
                    alive = true;
                    continue;
                }
                if (left >= climb) {
                    nxt[used] = Math.max(nxt[used], left - climb);
                    alive = true;
                }
                if (used < ladders) {
                    nxt[used + 1] = Math.max(nxt[used + 1], left);
                    alive = true;
                }
            }
            if (!alive) return i;
            most = nxt;
        }
        return heights.length - 1;
    }
}
