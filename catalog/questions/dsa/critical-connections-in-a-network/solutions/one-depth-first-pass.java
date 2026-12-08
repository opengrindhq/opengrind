class Solution {
    public List<List<Integer>> criticalConnections(int n, int[][] connections) {
        List<List<Integer>> graph = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            graph.add(new ArrayList<>());
        }
        for (int[] c : connections) {
            graph.get(c[0]).add(c[1]);
            graph.get(c[1]).add(c[0]);
        }
        int[] disc = new int[n];
        Arrays.fill(disc, -1);
        int[] low = new int[n];
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        int[] nextIndex = new int[n];
        List<List<Integer>> bridges = new ArrayList<>();
        int clock = 0;
        disc[0] = low[0] = clock++;
        // An explicit stack instead of recursion, so long lines of servers cannot overflow.
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int u = stack.peek();
            if (nextIndex[u] < graph.get(u).size()) {
                int v = graph.get(u).get(nextIndex[u]++);
                if (disc[v] == -1) {
                    parent[v] = u;
                    disc[v] = low[v] = clock++;
                    stack.push(v);
                } else if (v != parent[u]) {
                    low[u] = Math.min(low[u], disc[v]);
                }
            } else {
                stack.pop();
                int p = parent[u];
                if (p != -1) {
                    low[p] = Math.min(low[p], low[u]);
                    if (low[u] > disc[p]) {
                        bridges.add(Arrays.asList(p, u));
                    }
                }
            }
        }
        return bridges;
    }
}
