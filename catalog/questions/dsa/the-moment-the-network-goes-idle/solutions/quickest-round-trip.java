import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.List;

class Solution {
    public int networkBecomesIdle(int[][] edges, int[] patience) {
        int n = patience.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            adj.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] dist = new int[n];
        java.util.Arrays.fill(dist, -1);
        dist[0] = 0;
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        queue.add(0);
        while (!queue.isEmpty()) {
            int u = queue.poll();
            for (int v : adj.get(u)) {
                if (dist[v] < 0) {
                    dist[v] = dist[u] + 1;
                    queue.add(v);
                }
            }
        }
        int idle = 0;
        for (int i = 1; i < n; i++) {
            int roundTrip = 2 * dist[i];
            // The last resend is the latest multiple of patience[i] that is still before the reply lands.
            int lastSend = (roundTrip - 1) / patience[i] * patience[i];
            idle = Math.max(idle, lastSend + roundTrip + 1);
        }
        return idle;
    }
}
