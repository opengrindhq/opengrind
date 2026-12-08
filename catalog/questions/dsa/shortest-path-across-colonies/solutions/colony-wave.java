class Solution {
    public int shortestPath(int colonies, int houses, int[][] paths, int sourceColony, int sourceHouse, int targetColony, int targetHouse) {
        int total = colonies * houses;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < total; i++) adj.add(new ArrayList<>());
        for (int[] p : paths) adj.get(p[0] * houses + p[1]).add(p[2] * houses + p[3]);
        int start = sourceColony * houses + sourceHouse;
        int goal = targetColony * houses + targetHouse;
        int[] dist = new int[total];
        Arrays.fill(dist, -1);
        dist[start] = 0;
        boolean[] opened = new boolean[colonies];
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        queue.add(start);
        while (!queue.isEmpty()) {
            int v = queue.poll();
            if (v == goal) return dist[v];
            int d = dist[v];
            int c = v / houses, h = v % houses;
            List<Integer> nxt = new ArrayList<>(adj.get(v));
            if (h == houses - 1 && c + 1 < colonies) nxt.add(v + 1);
            if (h == 0 && c > 0) nxt.add(v - 1);
            if (!opened[c]) {
                opened[c] = true;
                for (int u = c * houses; u < (c + 1) * houses; u++) nxt.add(u);
            }
            for (int u : nxt) {
                if (dist[u] == -1) {
                    dist[u] = d + 1;
                    queue.add(u);
                }
            }
        }
        return -1;
    }
}
