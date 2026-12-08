class Solution {
    public long maximumScoreAfterOperations(int[][] edges, int[] values) {
        int n = values.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        // Breadth-first order from the root: every node comes before its children.
        int[] parent = new int[n], order = new int[n];
        boolean[] seen = new boolean[n];
        int head = 0, tail = 0;
        order[tail++] = 0;
        seen[0] = true;
        while (head < tail) {
            int v = order[head++];
            for (int w : adj.get(v)) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    order[tail++] = w;
                }
            }
        }
        long[] childSum = new long[n], keep = new long[n];
        int[] childCount = new int[n];
        long total = 0;
        for (int v : values) total += v;
        for (int i = n - 1; i >= 0; i--) {
            int v = order[i];
            keep[v] = childCount[v] == 0 ? values[v] : Math.min((long) values[v], childSum[v]);
            if (v != 0) {
                childSum[parent[v]] += keep[v];
                childCount[parent[v]]++;
            }
        }
        return total - keep[0];
    }
}
