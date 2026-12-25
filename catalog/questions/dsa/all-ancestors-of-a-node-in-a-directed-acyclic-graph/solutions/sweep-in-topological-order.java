class Solution {
    public List<List<Integer>> getAncestors(int n, int[][] edges) {
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        int[] indegree = new int[n];
        for (int[] e : edges) {
            children.get(e[0]).add(e[1]);
            indegree[e[1]]++;
        }
        // Kahn's algorithm: a node joins the order once all its parents are in it.
        List<Integer> order = new ArrayList<>();
        for (int v = 0; v < n; v++) if (indegree[v] == 0) order.add(v);
        for (int i = 0; i < order.size(); i++) {
            for (int c : children.get(order.get(i))) {
                if (--indegree[c] == 0) order.add(c);
            }
        }
        boolean[][] ancestors = new boolean[n][n];
        for (int v : order) {
            for (int c : children.get(v)) {
                ancestors[c][v] = true;
                for (int u = 0; u < n; u++) if (ancestors[v][u]) ancestors[c][u] = true;
            }
        }
        List<List<Integer>> answer = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            List<Integer> row = new ArrayList<>();
            for (int u = 0; u < n; u++) if (ancestors[v][u]) row.add(u);
            answer.add(row);
        }
        return answer;
    }
}
