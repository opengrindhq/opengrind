class Solution {
    public int[] minimaxPath(int n, int[][] edges, int source, int destination) {
        // First pass: add edges, lightest first, until source and destination are joined.
        int[] uf = new int[n];
        for (int i = 0; i < n; i++) uf[i] = i;
        int[][] byWeight = edges.clone();
        Arrays.sort(byWeight, (e, f) -> Integer.compare(e[2], f[2]));
        int bottleneck = -1;
        for (int[] e : byWeight) {
            int a = e[0], b = e[1], weight = e[2];
            int ra = root(uf, a), rb = root(uf, b);
            if (ra != rb) uf[ra] = rb;
            if (root(uf, source) == root(uf, destination)) {
                bottleneck = weight;
                break;
            }
        }
        if (bottleneck < 0) return new int[0];

        // Second pass: the smallest total, using only edges no heavier than the bottleneck.
        List<List<int[]>> graph = new ArrayList<>();
        for (int i = 0; i < n; i++) graph.add(new ArrayList<>());
        for (int[] e : edges) {
            int i = e[0], j = e[1], cost = e[2];
            if (cost <= bottleneck) {
                graph.get(i).add(new int[]{j, cost});
                graph.get(j).add(new int[]{i, cost});
            }
        }
        long[] dist = new long[n];
        Arrays.fill(dist, -1);
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        dist[source] = 0;
        PriorityQueue<long[]> heap = new PriorityQueue<>((x, y) -> Long.compare(x[0], y[0]));
        heap.add(new long[]{0, source});
        while (!heap.isEmpty()) {
            long[] entry = heap.poll();
            long d = entry[0];
            int u = (int) entry[1];
            if (d != dist[u]) continue;
            for (int[] e : graph.get(u)) {
                int v = e[0], w = e[1];
                long reached = d + w;
                if (dist[v] < 0 || reached < dist[v]) {
                    dist[v] = reached;
                    parent[v] = u;
                    heap.add(new long[]{reached, v});
                }
            }
        }

        List<Integer> path = new ArrayList<>();
        for (int node = destination; node != -1; node = parent[node]) path.add(node);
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
