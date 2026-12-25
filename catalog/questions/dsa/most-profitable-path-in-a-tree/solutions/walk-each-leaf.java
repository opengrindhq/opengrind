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
        // Outward from node 0, so every node knows its parent.
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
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
        boolean found = false;
        int best = 0;
        int[] path = new int[n];
        for (int leaf = 1; leaf < n; leaf++) {
            if (adj.get(leaf).size() != 1) {
                continue;
            }
            // Climb from the leaf to node 0, then add Alice's shares in the order she walks.
            int length = 0;
            for (int u = leaf; u != -1; u = parent[u]) {
                path[length++] = u;
            }
            int income = 0;
            for (int aliceTime = 0; aliceTime < length; aliceTime++) {
                v = path[length - 1 - aliceTime];
                int share = 0;
                if (bobTime[v] == -1 || aliceTime < bobTime[v]) {
                    share = amount[v];
                } else if (aliceTime == bobTime[v]) {
                    share = amount[v] / 2;
                }
                income += share;
            }
            best = found ? Math.max(best, income) : income;
            found = true;
        }
        return best;
    }
}
