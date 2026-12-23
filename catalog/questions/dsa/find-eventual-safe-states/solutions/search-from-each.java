class Solution {
    public int[] eventualSafeNodes(int[][] graph) {
        List<Integer> safe = new ArrayList<>();
        for (int start = 0; start < graph.length; start++) {
            List<Integer> visited = new ArrayList<>();
            List<Integer> loop = findLoop(graph, start, visited);
            if (loop.isEmpty()) safe.add(start);
        }
        int[] result = new int[safe.size()];
        for (int k = 0; k < result.length; k++) result[k] = safe.get(k);
        return result;
    }

    // Depth-first search over the routes out of start. A route that returns to a node already on it
    // has gone round a loop: return that loop's nodes, or an empty list when every route ends.
    private List<Integer> findLoop(int[][] graph, int start, List<Integer> visited) {
        // 0 for a node not visited, 1 while it is on the current route, 2 once all its routes are explored
        int[] state = new int[graph.length];
        int[] next = new int[graph.length];  // which of each node's arrows to try next
        state[start] = 1;
        visited.add(start);
        List<Integer> route = new ArrayList<>();
        route.add(start);
        while (!route.isEmpty()) {
            int node = route.get(route.size() - 1);
            if (next[node] < graph[node].length) {
                int target = graph[node][next[node]++];
                if (state[target] == 0) {
                    state[target] = 1;
                    visited.add(target);
                    route.add(target);
                } else if (state[target] == 1) {
                    return new ArrayList<>(route.subList(route.indexOf(target), route.size()));
                }
            } else {
                state[node] = 2;
                route.remove(route.size() - 1);
            }
        }
        return new ArrayList<>();
    }
}
