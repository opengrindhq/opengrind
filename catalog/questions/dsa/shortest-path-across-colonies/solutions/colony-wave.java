class Solution {
    public int shortestPath(int colonies, int houses, int[][] paths, int sourceColony, int sourceHouse, int targetColony, int targetHouse) {
        int total = colonies * houses;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < total; i++) adj.add(new ArrayList<>());
        for (int[] p : paths) adj.get(p[0] * houses + p[1]).add(p[2] * houses + p[3]);
        int start = sourceColony * houses + sourceHouse;
        int goal = targetColony * houses + targetHouse;
        int[] dist = new int[total]; // fewest seconds to each house; -1 means no time yet
        Arrays.fill(dist, -1);
        dist[start] = 0;
        boolean[] opened = new boolean[colonies];
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        queue.add(start);
        while (!queue.isEmpty()) {
            int v = queue.poll();
            int c = v / houses, h = v % houses;
            int d = dist[v];
            if (v == goal) return d;
            List<Integer> moves = new ArrayList<>(adj.get(v)); // the houses to try from here
            if (h == houses - 1 && c + 1 < colonies) moves.add(v + 1);
            if (h == 0 && c > 0) moves.add(v - 1);
            if (!opened[c]) {
                // The first house taken here gives the whole colony its time, once.
                opened[c] = true;
                for (int u = c * houses; u < (c + 1) * houses; u++) moves.add(u);
            }
            int after = d + 1;
            for (int u : moves) {
                if (dist[u] == -1) {
                    dist[u] = after;
                    queue.add(u);
                }
            }
        }
        return -1;
    }
}
