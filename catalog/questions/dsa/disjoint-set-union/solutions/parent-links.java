class DisjointSet {
    private final int[] parent;
    private final int[] rank;
    private final int[] size;

    public DisjointSet(int n) {
        parent = new int[n];
        rank = new int[n];
        size = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
            size[i] = 1;
        }
    }

    public void unionByRank(int u, int v) {
        int ru = root(u), rv = root(v);
        if (ru == rv) return;
        if (rank[ru] < rank[rv]) {
            int t = ru;
            ru = rv;
            rv = t;
        }
        parent[rv] = ru;
        size[ru] += size[rv];
        if (rank[ru] == rank[rv]) rank[ru]++;
    }

    public void unionBySize(int u, int v) {
        int ru = root(u), rv = root(v);
        if (ru == rv) return;
        if (size[ru] < size[rv]) {
            int t = ru;
            ru = rv;
            rv = t;
        }
        parent[rv] = ru;
        size[ru] += size[rv];
        if (rank[ru] == rank[rv]) rank[ru]++;
    }

    public boolean find(int u, int v) {
        int ru = root(u), rv = root(v);
        return ru == rv;
    }

    private int root(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
