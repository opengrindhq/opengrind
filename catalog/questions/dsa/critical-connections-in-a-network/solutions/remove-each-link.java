class Solution {
    public List<List<Integer>> criticalConnections(int n, int[][] connections) {
        List<List<Integer>> result = new ArrayList<>();
        for (int index = 0; index < connections.length; index++) {
            int a = connections[index][0], b = connections[index][1];
            // Build the network without this one link.
            List<List<Integer>> graph = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                graph.add(new ArrayList<>());
            }
            for (int other = 0; other < connections.length; other++) {
                if (other != index) {
                    int x = connections[other][0], y = connections[other][1];
                    graph.get(x).add(y);
                    graph.get(y).add(x);
                }
            }
            // Search from server 0; if some server is never reached, this link is critical.
            Set<Integer> reached = new HashSet<>();
            reached.add(0);
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(0);
            while (!stack.isEmpty()) {
                int u = stack.pop();
                for (int v : graph.get(u)) {
                    if (!reached.contains(v)) {
                        reached.add(v);
                        stack.push(v);
                    }
                }
            }
            if (reached.size() < n) {
                result.add(Arrays.asList(a, b));
            }
        }
        return result;
    }
}
