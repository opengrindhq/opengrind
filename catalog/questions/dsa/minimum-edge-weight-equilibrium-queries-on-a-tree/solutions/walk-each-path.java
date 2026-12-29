class Solution {
    public int[] minOperationsQueries(int n, int[][] edges, int[][] queries) {
        ArrayList<int[]>[] adj = new ArrayList[n];
        for (int i = 0; i < n; i++) adj[i] = new ArrayList<>();
        for (int[] e : edges) {
            adj[e[0]].add(new int[]{e[1], e[2]});
            adj[e[1]].add(new int[]{e[0], e[2]});
        }
        int[] depth = new int[n];
        int[] parent = new int[n];
        int[] weight = new int[n]; // weight[v] is the weight of the edge from v up to its parent
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int head = 0, tail = 0;
        order[tail++] = 0;
        seen[0] = true;
        while (head < tail) {
            int v = order[head++];
            for (int[] e : adj[v]) {
                int u = e[0];
                if (seen[u]) continue;
                seen[u] = true;
                parent[u] = v;
                weight[u] = e[1];
                depth[u] = depth[v] + 1;
                order[tail++] = u;
            }
        }

        int[] answers = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int x = queries[i][0], y = queries[i][1];
            ArrayList<Integer> path = new ArrayList<>(); // the lower end of each edge passed
            int[] counts = new int[27];
            int kept = 0; // the most common weight so far
            int changes = 0;
            while (x != y) {
                int node;
                if (depth[x] >= depth[y]) {
                    node = x;
                    x = parent[x];
                } else {
                    node = y;
                    y = parent[y];
                }
                path.add(node);
                int w = weight[node];
                counts[w]++;
                if (counts[w] > counts[kept]) kept = w;
                changes = path.size() - counts[kept];
            }
            answers[i] = changes;
        }
        return answers;
    }
}
