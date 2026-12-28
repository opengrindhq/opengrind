class Solution {
    private static final long LIMIT = 2000000000L;
    private static final long INF = 1000000000000000000L;

    private int n;
    private int[][] edges;
    private int[] unknown;
    private List<List<int[]>> adj;  // each entry is {neighbour, edge index}

    public List<List<Integer>> modifiedGraphEdges(int n, int[][] edges, int source, int destination, int target) {
        this.n = n;
        this.edges = edges;
        adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        List<Integer> unk = new ArrayList<>();
        for (int i = 0; i < edges.length; i++) {
            adj.get(edges[i][0]).add(new int[]{edges[i][1], i});
            adj.get(edges[i][1]).add(new int[]{edges[i][0], i});
            if (edges[i][2] == -1) unk.add(i);
        }
        unknown = new int[unk.size()];
        for (int j = 0; j < unknown.length; j++) unknown[j] = unk.get(j);
        int m = unknown.length;

        long top = distEnd(0, source, destination);
        if (top < target) return new ArrayList<>();
        if (top == target) return toOutput(weightsWith(0));
        long bottom = distEnd(m, source, destination);
        if (bottom > target) return new ArrayList<>();

        // distEnd never rises as k grows, so find the first k that reaches the target.
        int lo = 1, hi = m;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            long shortest = distEnd(mid, source, destination);
            if (shortest <= target) hi = mid;
            else lo = mid + 1;
        }

        long[] w = weightsWith(lo - 1);
        int e = unknown[lo - 1];
        int u = edges[e][0], v = edges[e][1];
        long[] ds = distFrom(w, source, e);
        long[] dt = distFrom(w, destination, e);
        // The shortest route through e is w[e] plus two distances that avoid e. Pick w[e] so it totals the target.
        long oneWay = ds[u] + dt[v];
        long otherWay = ds[v] + dt[u];
        long rest = Math.min(oneWay, otherWay);
        long fixed = target - rest;
        w[e] = fixed;
        return toOutput(w);
    }

    // The first k unknown edges get weight 1; the rest get the largest allowed weight.
    private long[] weightsWith(int k) {
        long[] w = new long[edges.length];
        for (int i = 0; i < edges.length; i++) w[i] = edges[i][2];
        for (int j = 0; j < unknown.length; j++) w[unknown[j]] = j < k ? 1 : LIMIT;
        return w;
    }

    private long distEnd(int k, int source, int destination) {
        return distFrom(weightsWith(k), source, -1)[destination];
    }

    // Dijkstra from start, ignoring the edge numbered skip.
    private long[] distFrom(long[] w, int start, int skip) {
        long[] dist = new long[n];
        Arrays.fill(dist, INF);
        dist[start] = 0;
        PriorityQueue<long[]> heap = new PriorityQueue<>((x, y) -> Long.compare(x[0], y[0]));
        heap.add(new long[]{0, start});
        while (!heap.isEmpty()) {
            long[] top = heap.poll();
            int u = (int) top[1];
            if (top[0] > dist[u]) continue;
            for (int[] step : adj.get(u)) {
                int v = step[0], i = step[1];
                if (i != skip && top[0] + w[i] < dist[v]) {
                    dist[v] = top[0] + w[i];
                    heap.add(new long[]{dist[v], v});
                }
            }
        }
        return dist;
    }

    private List<List<Integer>> toOutput(long[] w) {
        List<List<Integer>> out = new ArrayList<>();
        for (int i = 0; i < edges.length; i++) {
            out.add(Arrays.asList(edges[i][0], edges[i][1], (int) w[i]));
        }
        return out;
    }
}
