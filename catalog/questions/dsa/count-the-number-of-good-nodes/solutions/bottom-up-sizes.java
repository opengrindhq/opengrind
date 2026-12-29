class Solution {
    public int countGoodNodes(int[][] edges) {
        int n = edges.length + 1;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        seen[0] = true;
        int[] order = new int[n];
        int count = 0;
        Deque<Integer> todo = new ArrayDeque<>();
        todo.push(0);
        while (!todo.isEmpty()) {
            int node = todo.pop();
            order[count++] = node;
            for (int nxt : adj.get(node)) {
                if (!seen[nxt]) {
                    seen[nxt] = true;
                    parent[nxt] = node;
                    todo.push(nxt);
                }
            }
        }

        int[] size = new int[n];
        Arrays.fill(size, 1);
        for (int i = n - 1; i >= 0; i--) {
            int node = order[i];
            int above = parent[node];
            if (above >= 0) size[above] += size[node];
        }

        int good = 0;
        for (int node = 0; node < n; node++) {
            int first = -1;
            boolean ok = true;
            for (int c : adj.get(node)) {
                if (c == parent[node]) continue;
                if (first < 0) {
                    first = size[c];
                } else if (size[c] != first) {
                    ok = false;
                    break;
                }
            }
            if (ok) good++;
        }
        return good;
    }
}
