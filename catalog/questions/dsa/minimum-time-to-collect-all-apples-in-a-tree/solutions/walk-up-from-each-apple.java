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
        // Parent of every vertex when the tree is rooted at 0.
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
        // paid marks the lower end of every edge that must be walked. The start is never marked.
        boolean[] paid = new boolean[n];
        int count = 0;
        for (int v = 0; v < n; v++) {
            if (hasApple[v]) {
                int u = v;
                while (u != 0) {
                    int child = u;
                    u = parent[child];
                    if (!paid[child]) {
                        paid[child] = true;
                        count++;
                    }
                }
            }
        }
        int seconds = 2 * count;
        return seconds;
    }
}
