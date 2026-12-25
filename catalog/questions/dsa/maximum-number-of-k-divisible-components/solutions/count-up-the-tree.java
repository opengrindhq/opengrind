class Solution {
    public int maxKDivisibleComponents(int n, int[][] edges, int[] values, int k) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int filled = 0;
        Deque<Integer> pending = new ArrayDeque<>();
        pending.push(0);
        seen[0] = true;
        while (!pending.isEmpty()) {
            int node = pending.pop();
            order[filled++] = node;
            for (int nxt : adj.get(node)) {
                if (!seen[nxt]) {
                    seen[nxt] = true;
                    parent[nxt] = node;
                    pending.push(nxt);
                }
            }
        }
        long[] rem = new long[n];
        for (int i = 0; i < n; i++) rem[i] = values[i] % k;
        int count = 0;
        for (int i = n - 1; i >= 0; i--) {
            int node = order[i];
            int p = parent[node];
            long left = rem[node];  // complete: every node below has been taken already
            if (left == 0) {
                count++;  // a finished piece: it can be cut off, and adds nothing to its parent
            } else if (p != -1) {
                long total = rem[p] + left;
                rem[p] = total % k;
            }
        }
        return count;
    }
}
