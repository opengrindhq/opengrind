class Solution {
    public int[] topologicalOrder(int[][] adj) {
        int n = adj.length;
        int[] inCount = new int[n];
        for (int[] targets : adj)
            for (int v : targets) inCount[v]++;
        int[] order = new int[n]; // the part from head on is the queue of free nodes
        int size = 0;
        for (int u = 0; u < n; u++)
            if (inCount[u] == 0) order[size++] = u;
        for (int head = 0; head < size; head++) {
            int u = order[head];
            for (int v : adj[u])
                if (--inCount[v] == 0) order[size++] = v;
        }
        return order;
    }
}
