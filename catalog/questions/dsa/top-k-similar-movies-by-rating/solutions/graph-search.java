class Solution {
    public int[] topKSimilar(int[] ratings, int[][] edges, int target, int k) {
        int n = ratings.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        boolean[] seen = new boolean[n];
        seen[target] = true;
        Deque<Integer> todo = new ArrayDeque<>();
        todo.push(target);
        List<Integer> found = new ArrayList<>();
        while (!todo.isEmpty()) {
            int u = todo.pop();
            for (int v : adj.get(u)) {
                if (!seen[v]) {
                    seen[v] = true;
                    found.add(v);
                    todo.push(v);
                }
            }
        }
        found.sort((a, b) -> ratings[a] != ratings[b] ? ratings[b] - ratings[a] : a - b);
        int m = Math.min(k, found.size());
        int[] out = new int[m];
        for (int i = 0; i < m; i++) out[i] = found.get(i);
        return out;
    }
}
