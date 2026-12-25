class Solution {
    public int secondMinimum(int n, int[][] edges, int time, int change) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) {
            adj.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        // Intersections reachable with exactly k roads, for k = 0, 1, 2, ... until two road counts reach n.
        boolean[] reachable = new boolean[n + 1];
        reachable[1] = true;
        List<Integer> counts = new ArrayList<>();
        int k = 0;
        while (counts.size() < 2) {
            if (reachable[n]) counts.add(k);
            boolean[] next = new boolean[n + 1];
            for (int u = 1; u <= n; u++) {
                if (!reachable[u]) continue;
                for (int v : adj.get(u)) next[v] = true;
            }
            reachable = next;
            k++;
        }
        // The lights depend only on how many roads have been crossed, so walk that many roads.
        long t = 0;
        for (int road = 1; road <= counts.get(1); road++) {
            long phase = t / change;
            long leave = phase % 2 == 0 ? t : (phase + 1) * change;  // an odd phase is red: wait for green
            t = leave + time;
        }
        return (int) t;
    }
}
