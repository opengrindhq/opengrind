class TreeAncestor {
    private final int[] parent;

    public TreeAncestor(int n, int[] parent) {
        this.parent = parent;
    }

    public int getKthAncestor(int node, int k) {
        for (int step = 1; step <= k; step++) {
            node = parent[node];
            if (node == -1) break;
        }
        return node;
    }
}
