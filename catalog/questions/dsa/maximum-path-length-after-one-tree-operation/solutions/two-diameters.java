class Solution {
    public int longestPathAfterOneOperation(int[][] firstEdges, int[][] secondEdges) {
        return treeDiameter(firstEdges) + treeDiameter(secondEdges) + 1;
    }

    private int treeDiameter(int[][] edges) {
        int n = edges.length + 1;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            adj.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int end = farthest(adj, 0)[0];
        return farthest(adj, end)[1];
    }

    private int[] farthest(List<List<Integer>> adj, int start) {
        int[] dist = new int[adj.size()];
        Arrays.fill(dist, -1);
        dist[start] = 0;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(start);
        int far = start;
        while (!stack.isEmpty()) {
            int u = stack.pop();
            for (int v : adj.get(u)) {
                if (dist[v] < 0) {
                    dist[v] = dist[u] + 1;
                    stack.push(v);
                    if (dist[v] > dist[far]) {
                        far = v;
                    }
                }
            }
        }
        return new int[] {far, dist[far]};
    }
}
