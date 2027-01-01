class Solution {
    public int countNodes(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] parent = new int[n];
        boolean[] seen = new boolean[n];
        int[] queue = new int[n];
        int head = 0, tail = 0;
        queue[tail++] = 0;
        seen[0] = true;
        while (head < tail) {
            int u = queue[head++];
            for (int v : adj.get(u)) {
                if (!seen[v]) {
                    seen[v] = true;
                    parent[v] = u;
                    queue[tail++] = v;
                }
            }
        }
        int[] children = new int[n];
        for (int v = 1; v < n; v++) children[parent[v]]++;
        int count = 0;
        for (int v = 1; v < n; v++) {
            int mine = children[v];
            int above = children[parent[v]];
            if (mine > above) count++;
        }
        return count;
    }
}
