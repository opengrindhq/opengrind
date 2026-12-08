class Solution {
    public int countPaths(int n, int[][] edges, int source) {
        final long MOD = 1000000007L;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        int[] indeg = new int[n + 1];
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            indeg[e[1]]++;
        }
        int[] order = new int[n];
        int size = 0;
        for (int v = 1; v <= n; v++)
            if (indeg[v] == 0) order[size++] = v;
        for (int i = 0; i < size; i++) {
            int v = order[i];
            for (int w : adj.get(v))
                if (--indeg[w] == 0) order[size++] = w;
        }
        long[] ways = new long[n + 1];
        ways[source] = 1;
        for (int i = 0; i < size; i++) {
            int v = order[i];
            if (ways[v] == 0) continue;
            for (int w : adj.get(v)) ways[w] = (ways[w] + ways[v]) % MOD;
        }
        long total = 0;
        for (int v = 1; v <= n; v++) total = (total + ways[v]) % MOD;
        return (int) total;
    }
}
