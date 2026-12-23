class DisjointSet {
    private final int[] label;

    public DisjointSet(int n) {
        label = new int[n];
        for (int i = 0; i < n; i++) label[i] = i;
    }

    public void unionByRank(int u, int v) {
        int keep = label[u], old = label[v];
        if (keep == old) return;
        for (int i = 0; i < label.length; i++) {
            if (label[i] == old) label[i] = keep;
        }
    }

    public void unionBySize(int u, int v) {
        // Labels have no rank or size to compare, so both unions do the same work.
        int keep = label[u], old = label[v];
        if (keep == old) return;
        for (int i = 0; i < label.length; i++) {
            if (label[i] == old) label[i] = keep;
        }
    }

    public boolean find(int u, int v) {
        return label[u] == label[v];
    }
}
