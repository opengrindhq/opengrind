class Solution {
    public int[] minimaxPath(int n, int[][] edges, int source, int destination) {
        int[] uf = new int[n];
        for (int i = 0; i < n; i++) uf[i] = i;
        int[][] byWeight = edges.clone();
        Arrays.sort(byWeight, (a, b) -> Integer.compare(a[2], b[2]));
        int bottleneck = -1;
        for (int[] e : byWeight) {
            int ru = root(uf, e[0]), rv = root(uf, e[1]);
            if (ru != rv) uf[ru] = rv;
            if (root(uf, source) == root(uf, destination)) {
                bottleneck = e[2];
                break;
            }
        }
        if (bottleneck < 0) return new int[0];
        List<List<int[]>> graph = new ArrayList<>();
        for (int i = 0; i < n; i++) graph.add(new ArrayList<>());
        for (int[] e : edges) {
            if (e[2] <= bottleneck) {
                graph.get(e[0]).add(new int[]{e[1], e[2]});
                graph.get(e[1]).add(new int[]{e[0], e[2]});
            }
        }
        long[] dist = new long[n];
        Arrays.fill(dist, -1);
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        dist[source] = 0;
        PriorityQueue<long[]> pq = new PriorityQueue<>((x, y) -> Long.compare(x[0], y[0]));
        pq.add(new long[]{0, source});
        while (!pq.isEmpty()) {
            long[] cur = pq.poll();
            int u = (int) cur[1];
            if (cur[0] != dist[u]) continue;
            for (int[] e : graph.get(u)) {
                int v = e[0];
                long nd = cur[0] + e[1];
                if (dist[v] < 0 || nd < dist[v]) {
                    dist[v] = nd;
                    parent[v] = u;
                    pq.add(new long[]{nd, v});
                }
            }
        }
        List<Integer> path = new ArrayList<>();
        for (int v = destination; v != -1; v = parent[v]) path.add(v);
        Collections.reverse(path);
        int[] result = new int[path.size() + 2];
        result[0] = bottleneck;
        result[1] = (int) dist[destination];
        for (int i = 0; i < path.size(); i++) result[i + 2] = path.get(i);
        return result;
    }

    private static int root(int[] uf, int x) {
        while (uf[x] != x) {
            uf[x] = uf[uf[x]];
            x = uf[x];
        }
        return x;
    }
}
