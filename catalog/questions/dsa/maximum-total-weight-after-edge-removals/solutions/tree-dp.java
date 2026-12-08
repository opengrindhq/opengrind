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
            int v = stack[--top];
            order[count++] = v;
            for (int[] p : adj.get(v)) {
                if (!seen[p[0]]) {
                    seen[p[0]] = true;
                    parent[p[0]] = v;
                    stack[top++] = p[0];
                }
            }
        }
        // freeBest[v]: the parent edge of v is removed. keptBest[v]: it is kept, so v may keep one fewer child edge.
        long[] freeBest = new long[n];
        long[] keptBest = new long[n];
        for (int idx = n - 1; idx >= 0; idx--) {
            int v = order[idx];
            long base = 0;
            List<Long> gains = new ArrayList<>();
            for (int[] p : adj.get(v)) {
                int u = p[0];
                if (u == parent[v]) continue;
                base += freeBest[u];
                gains.add(keptBest[u] + p[1] - freeBest[u]);
            }
            gains.sort(Collections.reverseOrder());
            long a = base;
            long b = base;
            for (int i = 0; i < gains.size() && gains.get(i) > 0; i++) {
                if (i < k) a += gains.get(i);
                if (i < k - 1) b += gains.get(i);
            }
            freeBest[v] = a;
            keptBest[v] = b;
        }
        return freeBest[0];
    }
}
