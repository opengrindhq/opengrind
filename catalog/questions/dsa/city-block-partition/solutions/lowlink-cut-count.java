class Solution {
    public int criticalBlocks(String top, String bottom) {
        int n = top.length();
        int total = 2 * n;
        boolean[] isOpen = new boolean[total];
        for (int c = 0; c < n; c++) {
            isOpen[c] = top.charAt(c) == '.';
            isOpen[n + c] = bottom.charAt(c) == '.';
        }
        int start = -1;
        for (int v = 0; v < total; v++) {
            if (isOpen[v]) { start = v; break; }
        }
        if (start < 0) return 0;
        int[][] adj = new int[total][3];
        int[] deg = new int[total];
        for (int v = 0; v < total; v++) {
            if (!isOpen[v]) continue;
            int c = v % n;
            int partner = v < n ? v + n : v - n;
            if (isOpen[partner]) adj[v][deg[v]++] = partner;
            if (c > 0 && isOpen[v - 1]) adj[v][deg[v]++] = v - 1;
            if (c < n - 1 && isOpen[v + 1]) adj[v][deg[v]++] = v + 1;
        }
        int[] disc = new int[total];
        Arrays.fill(disc, -1);
        int[] low = new int[total];
        Arrays.fill(low, -1);
        int[] parent = new int[total];
        Arrays.fill(parent, -1);
        int[] cuts = new int[total];
        int[] nxt = new int[total];
        int[] path = new int[total];
        int sp = 0;
        disc[start] = low[start] = 0;
        int timer = 1;
        int reach;  // the low worked out at this step
        path[sp++] = start;
        while (sp > 0) {
            int v = path[sp - 1];
            if (nxt[v] < deg[v]) {
                int w = adj[v][nxt[v]++];
                if (disc[w] == -1) {
                    parent[w] = v;
                    disc[w] = low[w] = reach = timer++;
                    path[sp++] = w;
                } else if (w != parent[v]) {
                    low[v] = reach = Math.min(low[v], disc[w]);
                }
            } else {
                sp--;
                int p = parent[v];
                if (p != -1) {
                    if (low[v] >= disc[p]) cuts[p]++;
                    low[p] = reach = Math.min(low[p], low[v]);
                }
            }
        }
        int count = 0;
        for (int v = 0; v < total; v++) {
            if (isOpen[v]) {
                int pieces = parent[v] == -1 ? cuts[v] : cuts[v] + 1;
                if (pieces == 3) count++;
            }
        }
        return count;
    }
}
