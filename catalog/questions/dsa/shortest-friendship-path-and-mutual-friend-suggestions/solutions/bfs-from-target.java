class Solution {
    public List<List<Integer>> friendshipPath(int[][] graph, int source, int target) {
        int n = graph.length;
        // dist[u] is how many hops user u is from the target. -1 means not reached.
        int[] dist = new int[n];
        Arrays.fill(dist, -1);
        dist[target] = 0;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(target);
        while (!queue.isEmpty()) {
            int u = queue.poll();
            int hops = dist[u] + 1;
            for (int v : graph[u]) {
                if (dist[v] == -1) {
                    dist[v] = hops;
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
                // Every friend one hop closer can still finish on time, so the smallest one wins.
                int need = dist[cur] - 1;
                int[] friends = graph[cur];
                int best = -1;
                for (int v : friends) {
                    if (dist[v] == need && (best == -1 || v < best)) best = v;
                }
                path.add(best);
                cur = best;
            }
        }
        // The source and its friends are never suggested.
        boolean[] blocked = new boolean[n];
        blocked[source] = true;
        for (int f : graph[source]) blocked[f] = true;
        int[] counts = new int[n];
        for (int f : graph[source]) {
            for (int other : graph[f]) {
                if (!blocked[other]) counts[other]++;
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
