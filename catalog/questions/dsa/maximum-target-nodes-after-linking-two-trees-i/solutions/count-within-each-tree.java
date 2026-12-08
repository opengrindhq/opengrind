class Solution {
    public int[] maxTargetNodes(int[][] edges1, int[][] edges2, int k) {
        int[] first = reachCounts(edges1, k);
        int best = 0;
        if (k > 0) {
            for (int count : reachCounts(edges2, k - 1)) {
                best = Math.max(best, count);
            }
        }
        for (int i = 0; i < first.length; i++) {
            first[i] += best;
        }
        return first;
    }

    private static int[] reachCounts(int[][] edges, int limit) {
        int size = edges.length + 1;
        List<List<Integer>> graph = new ArrayList<>();
        for (int i = 0; i < size; i++) {
            graph.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            graph.get(e[0]).add(e[1]);
            graph.get(e[1]).add(e[0]);
        }
        int[] counts = new int[size];
        for (int source = 0; source < size; source++) {
            int[] dist = new int[size];
            Arrays.fill(dist, -1);
            dist[source] = 0;
            int[] order = new int[size];
            int tail = 0;
            order[tail++] = source;
            for (int head = 0; head < tail; head++) {
                int node = order[head];
                if (dist[node] == limit) {
                    continue;
                }
                for (int nxt : graph.get(node)) {
                    if (dist[nxt] < 0) {
                        dist[nxt] = dist[node] + 1;
                        order[tail++] = nxt;
                    }
                }
            }
            counts[source] = tail;
        }
        return counts;
    }
}
