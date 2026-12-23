class Solution {
    public int[] eventualSafeNodes(int[][] graph) {
        int n = graph.length;
        // incoming.get(v) lists the nodes with an arrow to v. pending[u] counts the arrows out of u
        // that still lead to nodes not yet known to be safe.
        List<List<Integer>> incoming = new ArrayList<>();
        for (int i = 0; i < n; i++) incoming.add(new ArrayList<>());
        int[] pending = new int[n];
        for (int u = 0; u < n; u++) {
            pending[u] = graph[u].length;
            for (int target : graph[u]) incoming.get(target).add(u);
        }
        ArrayDeque<Integer> ready = new ArrayDeque<>();
        for (int u = 0; u < n; u++) {
            if (pending[u] == 0) ready.add(u);
        }
        boolean[] safe = new boolean[n];
        while (!ready.isEmpty()) {
            int v = ready.poll();
            safe[v] = true;
            for (int u : incoming.get(v)) {
                if (--pending[u] == 0) ready.add(u);
            }
        }
        int count = 0;
        for (boolean s : safe) {
            if (s) count++;
        }
        int[] result = new int[count];
        int k = 0;
        for (int u = 0; u < n; u++) {
            if (safe[u]) result[k++] = u;
        }
        return result;
    }
}
