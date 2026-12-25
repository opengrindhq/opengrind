class Solution {
    public int reachableNodes(int n, int[][] edges, int[] restricted) {
        Set<Integer> blocked = new HashSet<>();
        for (int r : restricted) blocked.add(r);
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        // Find each node's parent with a search from node 0.
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        seen[0] = true;
        List<Integer> queue = new ArrayList<>();
        queue.add(0);
        for (int i = 0; i < queue.size(); i++) {
            int node = queue.get(i);
            for (int nxt : adj.get(node)) {
                if (!seen[nxt]) {
                    seen[nxt] = true;
                    parent[nxt] = node;
                    queue.add(nxt);
                }
            }
        }

        int count = 0;
        for (int v = 0; v < n; v++) {
            // v is reachable when neither v nor any node above it is blocked.
            // path holds the nodes checked on this climb.
            int u = v;
            boolean clear = true;
            List<Integer> path = new ArrayList<>();
            while (u != -1) {
                path.add(u);
                if (blocked.contains(u)) {
                    clear = false;
                    break;
                }
                u = parent[u];
            }
            if (clear) count++;
        }
        return count;
    }
}
