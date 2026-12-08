class Solution {
    public int[] topologicalOrder(int[][] adj) {
        int n = adj.length;
        int[] inCount = new int[n];
        for (int[] targets : adj)
            for (int v : targets) inCount[v]++;
        int[] order = new int[n];
        int size = 0;
        for (int u = 0; u < n; u++)
            if (inCount[u] == 0) order[size++] = u;
        for (int head = 0; head < size; head++) {
            for (int v : adj[order[head]])
                if (--inCount[v] == 0) order[size++] = v;
        }
        return order;
    }
}
