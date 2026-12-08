import java.util.*;

class Solution {
    public int shortestPathLength(int[][] graph) {
        int n = graph.length;
        int full = (1 << n) - 1;
        // A state is (node we stand on, set of nodes touched so far). Each edge costs one step.
        boolean[][] seen = new boolean[n][1 << n];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        for (int v = 0; v < n; v++) {
            seen[v][1 << v] = true;
            queue.add(new int[] {v, 1 << v, 0});
        }
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int node = cur[0], visited = cur[1], steps = cur[2];
            if (visited == full) return steps;
            for (int nxt : graph[node]) {
                int nextVisited = visited | (1 << nxt);
                if (!seen[nxt][nextVisited]) {
                    seen[nxt][nextVisited] = true;
                    queue.add(new int[] {nxt, nextVisited, steps + 1});
                }
            }
        }
        return -1;
    }
}
