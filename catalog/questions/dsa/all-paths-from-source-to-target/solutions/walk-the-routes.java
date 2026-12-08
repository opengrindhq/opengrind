class Solution {
    public List<List<Integer>> allPathsSourceTarget(int[][] graph) {
        List<List<Integer>> routes = new ArrayList<>();
        List<Integer> route = new ArrayList<>();
        route.add(0);
        walk(graph, 0, route, routes);
        return routes;
    }

    private void walk(int[][] graph, int node, List<Integer> route, List<List<Integer>> routes) {
        if (node == graph.length - 1) {
            routes.add(new ArrayList<>(route));  // a copy: the route keeps changing
            return;
        }
        for (int next : graph[node]) {
            route.add(next);
            walk(graph, next, route, routes);
            route.remove(route.size() - 1);
        }
    }
}
