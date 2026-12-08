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
        double prob = 1.0;
        for (int i = 0; i < dist; i++) {
            int u = path.get(i);
            prob /= adj.get(u).size() - (u == 1 ? 0 : 1);
        }
        int targetChoices = adj.get(target).size() - (target == 1 ? 0 : 1);
        if (dist == t || targetChoices == 0) return prob;
        return 0.0;
    }
}
