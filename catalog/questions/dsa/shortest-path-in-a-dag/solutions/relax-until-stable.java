import java.util.*;

class Solution {
    public int[] shortestDagDistances(int n, int[][] edges) {
        // Relax every edge in the order given, and repeat until no distance changes.
        int[] dist = new int[n];
        Arrays.fill(dist, -1);
        dist[0] = 0;
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int[] e : edges) {
                int u = e[0], v = e[1], w = e[2];
                if (dist[u] != -1 && (dist[v] == -1 || dist[u] + w < dist[v])) {
                    dist[v] = dist[u] + w;
                    changed = true;
                }
            }
        }
        return dist;
    }
}
