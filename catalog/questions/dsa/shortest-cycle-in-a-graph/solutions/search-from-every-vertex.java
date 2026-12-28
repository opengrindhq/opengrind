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
            int shortest = Integer.MAX_VALUE; // the smallest length this start measures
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
                        // Two routes from the source meet at this edge, so together they close a cycle.
                        int length = distance[u] + distance[v] + 1;
                        shortest = Math.min(shortest, length);
                    }
                }
            }
            best = Math.min(best, shortest);
        }
        return best == Integer.MAX_VALUE ? -1 : best;
    }
}
