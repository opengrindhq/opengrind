import java.util.*;

class Solution {
    public int[] shortestDagDistances(int n, int[][] edges) {
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        int[] indegree = new int[n];
        for (int[] e : edges) {
            adj.get(e[0]).add(new int[] {e[1], e[2]});
            indegree[e[1]]++;
        }

        List<Integer> order = new ArrayList<>();
        ArrayDeque<Integer> ready = new ArrayDeque<>();
        for (int v = 0; v < n; v++) {
            if (indegree[v] == 0) ready.add(v);
        }
        while (!ready.isEmpty()) {
            int v = ready.poll();
            order.add(v);
            for (int[] step : adj.get(v)) {
                if (--indegree[step[0]] == 0) ready.add(step[0]);
            }
        }

        int[] dist = new int[n];
        Arrays.fill(dist, -1);
        dist[0] = 0;
        for (int v : order) {
            if (dist[v] == -1) continue;
            for (int[] step : adj.get(v)) {
                int candidate = dist[v] + step[1];
                if (dist[step[0]] == -1 || candidate < dist[step[0]]) dist[step[0]] = candidate;
            }
        }
        return dist;
    }
}
