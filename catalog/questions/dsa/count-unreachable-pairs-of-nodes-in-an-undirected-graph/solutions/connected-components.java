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

        boolean[] visited = new boolean[n];
        long unreachablePairs = 0;
        long remainingNodes = n;

        for (int i = 0; i < n; i++) {
            if (!visited[i]) {
                visited[i] = true;
                long componentSize = 0;
                ArrayDeque<Integer> stack = new ArrayDeque<>();
                stack.push(i);
                while (!stack.isEmpty()) {
                    int node = stack.pop();
                    componentSize++;
                    for (int neighbor : adj.get(node)) {
                        if (!visited[neighbor]) {
                            visited[neighbor] = true;
                            stack.push(neighbor);
                        }
                    }
                }
                remainingNodes -= componentSize;
                unreachablePairs += componentSize * remainingNodes;
            }
        }
        return unreachablePairs;
    }
}
