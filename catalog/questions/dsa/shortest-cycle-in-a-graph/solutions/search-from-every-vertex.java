class Solution {
    public int findShortestCycle(int n, int[][] edges) {
        List<List<Integer>> adjacency = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            adjacency.add(new ArrayList<>());
        }
        for (int[] edge : edges) {
            adjacency.get(edge[0]).add(edge[1]);
            adjacency.get(edge[1]).add(edge[0]);
        }
        int best = Integer.MAX_VALUE;
        for (int source = 0; source < n; source++) {
            int[] distance = new int[n];
            int[] cameFrom = new int[n];
            Arrays.fill(distance, -1);
            Arrays.fill(cameFrom, -1);
            distance[source] = 0;
            Deque<Integer> queue = new ArrayDeque<>();
            queue.add(source);
            while (!queue.isEmpty()) {
                int u = queue.poll();
                for (int v : adjacency.get(u)) {
                    if (distance[v] == -1) {
                        distance[v] = distance[u] + 1;
                        cameFrom[v] = u;
                        queue.add(v);
                    } else if (v != cameFrom[u]) {
                        best = Math.min(best, distance[u] + distance[v] + 1);
                    }
                }
            }
        }
        return best == Integer.MAX_VALUE ? -1 : best;
    }
}
