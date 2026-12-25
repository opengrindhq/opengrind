class Solution {
    public int mostProfitablePath(int[][] edges, int bob, int[] amount) {
        int n = amount.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            adj.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        // Breadth-first from node 0: Alice reaches each node after depth[v] seconds.
        int[] parent = new int[n];
        int[] depth = new int[n];
        boolean[] seen = new boolean[n];
        Arrays.fill(parent, -1);
        int[] order = new int[n];
        int head = 0, tail = 0;
        seen[0] = true;
        order[tail++] = 0;
        while (head < tail) {
            int v = order[head++];
            for (int w : adj.get(v)) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    depth[w] = depth[v] + 1;
                    order[tail++] = w;
                }
            }
        }
        // Bob's time at each node on his walk to node 0. Other nodes never see him.
        int[] bobTime = new int[n];
        Arrays.fill(bobTime, -1);
        int v = bob, t = 0;
        bobTime[v] = t;
        while (v != 0) {
            v = parent[v];
            t++;
            bobTime[v] = t;
        }
        long[] income = new long[n];
        long best = 0;
        boolean found = false;
        for (int i = 0; i < n; i++) {
            int u = order[i];
            long share;
            if (bobTime[u] == -1 || depth[u] < bobTime[u]) {
                share = amount[u];
            } else if (depth[u] == bobTime[u]) {
                share = amount[u] / 2;
            } else {
                share = 0;
            }
            long above = parent[u] == -1 ? 0 : income[parent[u]];
            income[u] = above + share;
            if (u != 0 && adj.get(u).size() == 1) {
                if (!found || income[u] > best) {
                    best = income[u];
                }
                found = true;
            }
        }
        return (int) best;
    }
}
