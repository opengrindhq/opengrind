class Solution {
    public int minTime(int n, int[][] edges, boolean[] hasApple) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            adj.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        // Breadth-first order from vertex 0: every vertex comes after its parent.
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int size = 0;
        order[size++] = 0;
        seen[0] = true;
        for (int i = 0; i < size; i++) {
            int v = order[i];
            for (int w : adj.get(v)) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    order[size++] = w;
                }
            }
        }
        // needed[v] is true when v or something beyond it holds an apple.
        boolean[] needed = hasApple.clone();
        int total = 0;
        for (int i = size - 1; i >= 0; i--) {
            int v = order[i];
            int p = parent[v];
            if (v != 0 && needed[v]) {
                total += 2;
                needed[p] = true;
            }
        }
        return total;
    }
}
