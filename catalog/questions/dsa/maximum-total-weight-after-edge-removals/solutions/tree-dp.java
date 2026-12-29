class Solution {
    public long maximizeSumOfWeights(int[][] edges, int k) {
        int n = edges.length + 1;
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(new int[]{e[1], e[2]});
            adj.get(e[1]).add(new int[]{e[0], e[2]});
        }
        // Walk the tree from node 0 without recursion, so a long path cannot overflow the stack.
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int count = 0;
        int[] stack = new int[n];
        int top = 0;
        stack[top++] = 0;
        seen[0] = true;
        while (top > 0) {
            int node = stack[--top];
            order[count++] = node;
            for (int[] p : adj.get(node)) {
                if (!seen[p[0]]) {
                    seen[p[0]] = true;
                    parent[p[0]] = node;
                    stack[top++] = p[0];
                }
            }
        }
        // removed[v]: best total in v's part of the tree when the edge to its parent is removed.
        // kept[v]: the same, when the edge to its parent is kept, so v has one slot fewer for its child edges.
        long[] removed = new long[n];
        long[] kept = new long[n];
        for (int idx = n - 1; idx >= 0; idx--) {
            int v = order[idx];
            long base = 0;
            List<Long> gains = new ArrayList<>();
            for (int[] p : adj.get(v)) {
                int u = p[0], w = p[1];
                if (u == parent[v]) continue;
                long withEdge = kept[u] + w;
                long withoutEdge = removed[u];
                base += withoutEdge;
                long gain = withEdge - withoutEdge;
                gains.add(gain);
            }
            gains.sort(Collections.reverseOrder());
            long allSlots = base;
            long oneFewer = base;
            for (int i = 0; i < gains.size() && gains.get(i) > 0; i++) {
                if (i < k) allSlots += gains.get(i);
                if (i < k - 1) oneFewer += gains.get(i);
            }
            removed[v] = allSlots;
            kept[v] = oneFewer;
        }
        return removed[0];
    }
}
