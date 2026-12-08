class Solution {
    public int[] reachableCounts(int n, int[] sources, int[] targets) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            adj.add(new ArrayList<>());
        }
        for (int k = 0; k < sources.length; k++) {
            adj.get(sources[k]).add(targets[k]);
        }
        int[] result = new int[n];
        for (int start = 0; start < n; start++) {
            boolean[] seen = new boolean[n];
            seen[start] = true;
            ArrayDeque<Integer> queue = new ArrayDeque<>();
            queue.add(start);
            int count = 0;
            while (!queue.isEmpty()) {
                int node = queue.poll();
                count++;
                for (int nxt : adj.get(node)) {
                    if (!seen[nxt]) {
                        seen[nxt] = true;
                        queue.add(nxt);
                    }
                }
            }
            result[start] = count;
        }
        return result;
    }
}
