class Solution {
    public int[] sumOfDistancesInTree(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        // Walk the tree from node 0, level by level, so no recursion is needed.
        int[] parent = new int[n];
        int[] depth = new int[n];
        boolean[] seen = new boolean[n];
        Arrays.fill(parent, -1);
        int[] order = new int[n];
        int count = 0;
        seen[0] = true;
        order[count++] = 0;
        for (int i = 0; i < count; i++) {
            int u = order[i];
            for (int v : adj.get(u)) {
                if (!seen[v]) {
                    seen[v] = true;
                    parent[v] = u;
                    depth[v] = depth[u] + 1;
                    order[count++] = v;
                }
            }
        }

        // size[u] counts u and every node below it. Going backwards, u is complete before it is added to its parent.
        int[] size = new int[n];
        Arrays.fill(size, 1);
        for (int i = n - 1; i >= 1; i--) {
            int u = order[i];
            int p = parent[u];
            size[p] += size[u];
        }

        int[] answer = new int[n];
        for (int d : depth) answer[0] += d;
        for (int i = 1; i < n; i++) {
            int u = order[i];
            // Crossing the edge from p to u brings u's side one step closer and takes every other node one step further.
            int p = parent[u];
            int closer = size[u];
            int further = n - closer;
            answer[u] = answer[p] + further - closer;
        }
        return answer;
    }
}
