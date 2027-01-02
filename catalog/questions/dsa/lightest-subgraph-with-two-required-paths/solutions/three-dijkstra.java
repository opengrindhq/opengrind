import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.PriorityQueue;

class Solution {
    private static final long INF = 1L << 62;

    private static long[] dijkstra(List<List<int[]>> graph, int start) {
        long[] dist = new long[graph.size()];
        Arrays.fill(dist, INF);
        dist[start] = 0;
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        heap.offer(new long[]{0, start});
        while (!heap.isEmpty()) {
            long[] top = heap.poll();
            int u = (int) top[1];
            if (top[0] > dist[u]) continue;
            for (int[] edge : graph.get(u)) {
                long nd = top[0] + edge[1];
                if (nd < dist[edge[0]]) {
                    dist[edge[0]] = nd;
                    heap.offer(new long[]{nd, edge[0]});
                }
            }
        }
        return dist;
    }

    public long minimumWeight(int n, int[][] edges, int src1, int src2, int dest) {
        List<List<int[]>> forward = new ArrayList<>();
        List<List<int[]>> backward = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            forward.add(new ArrayList<>());
            backward.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            forward.get(e[0]).add(new int[]{e[1], e[2]});
            backward.get(e[1]).add(new int[]{e[0], e[2]});
        }
        long[] fromSrc1 = dijkstra(forward, src1);
        long[] fromSrc2 = dijkstra(forward, src2);
        long[] toDest = dijkstra(backward, dest);
        long best = INF;
        for (int v = 0; v < n; v++)
            if (fromSrc1[v] < INF && fromSrc2[v] < INF && toDest[v] < INF) {
                long total = fromSrc1[v] + fromSrc2[v] + toDest[v];
                best = Math.min(best, total);
            }
        return best < INF ? best : -1;
    }
}
