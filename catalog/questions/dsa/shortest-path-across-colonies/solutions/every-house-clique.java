class Solution {
    public int shortestPath(int colonies, int houses, int[][] paths, int sourceColony, int sourceHouse, int targetColony, int targetHouse) {
        int total = colonies * houses;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < total; i++) adj.add(new ArrayList<>());
        for (int[] p : paths) adj.get(p[0] * houses + p[1]).add(p[2] * houses + p[3]);
        for (int colony = 0; colony < colonies; colony++) {
            int first = colony * houses, last = first + houses - 1;
            for (int v = first; v <= last; v++) {
                for (int u = first; u <= last; u++) {
                    if (u != v) adj.get(v).add(u);
                }
            }
            if (colony + 1 < colonies) {
                adj.get(last).add(last + 1);
                adj.get(last + 1).add(last);
            }
        }
        int start = sourceColony * houses + sourceHouse;
        int goal = targetColony * houses + targetHouse;
        int[] dist = new int[total]; // fewest seconds to each house; -1 means no time yet
        Arrays.fill(dist, -1);
        dist[start] = 0;
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        queue.add(start);
        while (!queue.isEmpty()) {
            int v = queue.poll();
            int c = v / houses, h = v % houses; // v is house h of colony c
            int d = dist[v];
            List<Integer> moves = adj.get(v);
            if (v == goal) return d;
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
