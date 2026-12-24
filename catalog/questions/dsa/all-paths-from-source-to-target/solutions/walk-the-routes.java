class Solution {
    public List<List<Integer>> allPathsSourceTarget(int[][] graph) {
        List<List<Integer>> routes = new ArrayList<>();
        List<Integer> route = new ArrayList<>();
        route.add(0);
        walk(graph, 0, route, routes);
        return routes;
    }

    private void walk(int[][] graph, int node, List<Integer> route, List<List<Integer>> routes) {
        int target = graph.length - 1;
        if (node == target) {
            routes.add(new ArrayList<>(route));  // a copy: the route keeps changing
            return;
        }
        for (int nxt : graph[node]) {
            route.add(nxt);
            walk(graph, nxt, route, routes);
            route.remove(route.size() - 1);  // take it off again, so the next arrow starts from this node
        }
    }
}
