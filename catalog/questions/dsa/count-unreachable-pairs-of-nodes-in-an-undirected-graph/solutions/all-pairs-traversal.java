class Solution {
    public long countPairs(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            adj.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        long unreachable = 0;
        for (int start = 0; start < n; start++) {
            boolean[] visited = new boolean[n];
            visited[start] = true;
            ArrayDeque<Integer> stack = new ArrayDeque<>();
            stack.push(start);
            int reachable = 0;
            while (!stack.isEmpty()) {
                int node = stack.pop();
                reachable++;
                for (int neighbor : adj.get(node)) {
                    if (!visited[neighbor]) {
                        visited[neighbor] = true;
                        stack.push(neighbor);
                    }
                }
            }
            int missed = n - reachable;
            unreachable += missed;
        }

        // Each pair was missed twice, once from each of its nodes.
        return unreachable / 2;
    }
}
