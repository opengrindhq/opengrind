class TreeAncestor {
    // up[j][v] is the node 2^j steps above v, or -1 if the climb passes the root.
    private final int[][] up;

    public TreeAncestor(int n, int[] parent) {
        int levels = 1;
        while ((1 << levels) <= n) levels++;
        up = new int[levels][n];
        up[0] = parent.clone();
        for (int j = 1; j < levels; j++)
            for (int v = 0; v < n; v++)
                up[j][v] = up[j - 1][v] == -1 ? -1 : up[j - 1][up[j - 1][v]];
    }

    public int getKthAncestor(int node, int k) {
        for (int j = 0; k != 0 && node != -1; j++, k >>= 1)
            if ((k & 1) != 0) node = up[j][node];
        return node;
    }
}
