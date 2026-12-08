class Solution {
    public List<List<Integer>> friendshipPath(int[][] graph, int source, int target) {
        int n = graph.length;
        int[] dist = new int[n];
        Arrays.fill(dist, -1);
        dist[target] = 0;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(target);
        while (!queue.isEmpty()) {
            int u = queue.poll();
            for (int v : graph[u]) {
                if (dist[v] == -1) {
                    dist[v] = dist[u] + 1;
                    queue.add(v);
                }
            }
        }
        List<Integer> path = new ArrayList<>();
        int distance = -1;
        if (dist[source] != -1) {
            distance = dist[source];
            path.add(source);
            int cur = source;
            while (cur != target) {
                int best = -1;
                for (int v : graph[cur]) {
                    if (dist[v] == dist[cur] - 1 && (best == -1 || v < best)) best = v;
                }
                cur = best;
                path.add(cur);
            }
        }
        boolean[] blocked = new boolean[n];
        blocked[source] = true;
        for (int f : graph[source]) blocked[f] = true;
        int[] counts = new int[n];
        for (int f : graph[source]) {
            for (int u : graph[f]) {
                if (!blocked[u]) counts[u]++;
            }
        }
        List<int[]> ranked = new ArrayList<>();
        for (int u = 0; u < n; u++) {
            if (counts[u] > 0) ranked.add(new int[]{counts[u], u});
        }
        ranked.sort((a, b) -> a[0] != b[0] ? Integer.compare(b[0], a[0]) : Integer.compare(a[1], b[1]));
        List<Integer> suggestions = new ArrayList<>();
        for (int[] r : ranked) suggestions.add(r[1]);
        List<List<Integer>> result = new ArrayList<>();
        result.add(path);
        result.add(Arrays.asList(distance));
        result.add(suggestions);
        return result;
    }
}
