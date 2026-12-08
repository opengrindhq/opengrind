class Solution {
    public int[] findPath(int n, int[][] edges, int start, int target) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        boolean[] visited = new boolean[n];
        visited[start] = true;
        // Each entry: a vertex on the route, and how many of its neighbours have been tried.
        Deque<int[]> route = new ArrayDeque<>();
        route.push(new int[]{start, 0});
        while (!route.isEmpty()) {
            int[] top = route.peek();
            int v = top[0];
            if (v == target) {
                int[] path = new int[route.size()];
                int k = 0;
                for (int[] f : route) path[k++] = f[0];
                return path;
            }
            if (top[1] < adj.get(v).size()) {
                int w = adj.get(v).get(top[1]);
                top[1]++;
                if (!visited[w]) {
                    visited[w] = true;
                    route.push(new int[]{w, 0});
                }
            } else {
                route.pop();
            }
        }
        return new int[0];
    }
}
