class Solution {
    public int[] minEdgeReversals(int n, int[][] edges) {
        // Each road is stored at both ends: +1 when walking along it, -1 when walking against it.
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(new int[]{e[1], 1});
            adj.get(e[1]).add(new int[]{e[0], -1});
        }
        // Walk the tree from node 0 and count the roads that point toward it.
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        int[] delta = new int[n];
        boolean[] visited = new boolean[n];
        int[] order = new int[n];
        int head = 0, tail = 0;
        visited[0] = true;
        order[tail++] = 0;
        int base = 0;
        while (head < tail) {
            int x = order[head++];
            for (int[] p : adj.get(x)) {
                int y = p[0], d = p[1];
                if (!visited[y]) {
                    visited[y] = true;
                    parent[y] = x;
                    delta[y] = d;
                    order[tail++] = y;
                    if (d == -1) base++;
                }
            }
        }
        // Moving the start across one road changes the count by exactly one.
        int[] answer = new int[n];
        answer[0] = base;
        for (int i = 1; i < tail; i++) {
            int child = order[i];
            int p = parent[child];
            answer[child] = answer[p] + delta[child];
        }
        return answer;
    }
}
