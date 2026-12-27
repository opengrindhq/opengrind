class Solution {
    public double frogPosition(int n, int[][] edges, int t, int target) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        // Root the tree at vertex 1 and record each vertex's parent.
        int[] parent = new int[n + 1];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n + 1];
        seen[1] = true;
        int[] todo = new int[n];
        int top = 0;
        todo[top++] = 1;
        while (top > 0) {
            int v = todo[--top];
            for (int w : adj.get(v)) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    todo[top++] = w;
                }
            }
        }
        List<Integer> path = new ArrayList<>();
        for (int v = target; v != -1; v = parent[v]) path.add(v);
        Collections.reverse(path);
        int dist = path.size() - 1;
        if (dist > t) return 0.0;
        // The frog can only reach path[second] at that second. Its ways on from u are every neighbour
        // except the parent, and vertex 1 has no parent.
        double prob = 1.0;
        for (int second = 1; second <= dist; second++) {
            int u = path.get(second - 1);
            int ways = adj.get(u).size() - (u == 1 ? 0 : 1);
            prob /= ways;
        }
        int onward = adj.get(target).size() - (target == 1 ? 0 : 1);
        int spare = t - dist;
        if (spare == 0 || onward == 0) return prob;
        return 0.0;
    }
}
