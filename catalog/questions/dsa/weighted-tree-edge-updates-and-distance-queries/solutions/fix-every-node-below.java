class Solution {
    public long weightedTreeQuerySum(int n, int[][] edges, int[][] queries) {
        List<int[]>[] adj = new ArrayList[n];
        for (int i = 0; i < n; i++) adj[i] = new ArrayList<>();
        for (int[] e : edges) {
            adj[e[0]].add(new int[]{e[1], e[2]});
            adj[e[1]].add(new int[]{e[0], e[2]});
        }
        List<Integer>[] children = new ArrayList[n];
        for (int i = 0; i < n; i++) children[i] = new ArrayList<>();
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        int[] weight = new int[n];
        int[] depth = new int[n];
        long[] dist = new long[n];
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int u = stack.pop();
            for (int[] e : adj[u]) {
                int v = e[0];
                if (v != parent[u]) {
                    parent[v] = u;
                    weight[v] = e[1];
                    depth[v] = depth[u] + 1;
                    dist[v] = dist[u] + e[1];
                    children[u].add(v);
                    stack.push(v);
                }
            }
        }
        long total = 0;
        for (int[] q : queries) {
            int kind = q[0], x = q[1], y = q[2], w = q[3];
            if (kind == 1) {
                int child = parent[x] == y ? x : y;
                long change = w - weight[child];
                weight[child] = w;
                List<Integer> below = new ArrayList<>();
                below.add(child);
                for (int i = 0; i < below.size(); i++) {
                    int node = below.get(i);
                    dist[node] += change;
                    below.addAll(children[node]);
                }
            } else {
                int a = x, b = y;
                while (a != b) {
                    if (depth[a] >= depth[b]) a = parent[a];
                    else b = parent[b];
                }
                int meet = a;
                long answer = dist[x] + dist[y] - 2 * dist[meet];
                total += answer;
            }
        }
        return total;
    }
}
