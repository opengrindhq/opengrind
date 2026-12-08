class Solution {
    public int maxThreshold(int[] sizes, int[][] edges, int k) {
        int n = sizes.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] parent = new int[n];
        int[] group = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
            group[i] = 1;
        }
        boolean[] added = new boolean[n];
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (x, y) -> Integer.compare(sizes[y], sizes[x]));
        for (int v : order) {
            added[v] = true;
            for (int w : adj.get(v)) {
                if (!added[w]) continue;
                int a = root(parent, v), b = root(parent, w);
                if (a == b) continue;
                if (group[a] < group[b]) {
                    int t = a;
                    a = b;
                    b = t;
                }
                parent[b] = a;
                group[a] += group[b];
            }
            if (group[root(parent, v)] >= k) return sizes[v];
        }
        return -1;
    }

    private static int root(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
