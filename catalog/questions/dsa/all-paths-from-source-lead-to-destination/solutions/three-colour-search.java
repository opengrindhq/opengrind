class Solution {
    public boolean allPathsLeadToDestination(int n, int[][] edges, int source, int destination) {
        List<List<Integer>> graph = new ArrayList<>();
        for (int i = 0; i < n; i++) graph.add(new ArrayList<>());
        for (int[] road : edges) {
            int a = road[0], b = road[1];
            graph.get(a).add(b);
        }
        if (!graph.get(destination).isEmpty()) return false;
        if (graph.get(source).isEmpty()) return source == destination;
        // 0: unseen, 1: on the walk, 2: finished, so every walk from here ends at the destination.
        int[] state = new int[n];
        state[source] = 1;
        Deque<int[]> stack = new ArrayDeque<>();
        stack.push(new int[]{source, 0});
        while (!stack.isEmpty()) {
            int[] top = stack.pop();
            int node = top[0], i = top[1];
            if (i == graph.get(node).size()) {
                state[node] = 2;
                continue;
            }
            stack.push(new int[]{node, i + 1});
            int nxt = graph.get(node).get(i);
            if (state[nxt] == 1) return false;
            if (state[nxt] == 2) continue;
            if (graph.get(nxt).isEmpty() && nxt != destination) return false;
            state[nxt] = 1;
            stack.push(new int[]{nxt, 0});
        }
        return true;
    }
}
