import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.PriorityQueue;

class Solution {
    public long minimumCost(String source, String target, char[] original, char[] changed, int[] cost) {
        final long INF = 1L << 60;
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i < 26; i++) adj.add(new ArrayList<>());
        for (int c = 0; c < original.length; c++) adj.get(original[c] - 'a').add(new int[] {changed[c] - 'a', cost[c]});
        long total = 0;
        // Each position gets its own search, so the same letter is searched from again for every repeat.
        for (int p = 0; p < source.length(); p++) {
            int start = source.charAt(p) - 'a', goal = target.charAt(p) - 'a';
            // dist[letter] is the cheapest way known to turn the start letter into that letter.
            long[] dist = new long[26];
            Arrays.fill(dist, INF);
            dist[start] = 0;
            PriorityQueue<long[]> heap = new PriorityQueue<>((x, y) -> Long.compare(x[0], y[0]));
            heap.add(new long[] {0, start});
            while (!heap.isEmpty()) {
                long[] top = heap.poll();
                long d = top[0];
                int u = (int) top[1];
                if (d > dist[u]) continue;
                for (int[] change : adj.get(u)) {
                    int v = change[0], z = change[1];
                    if (d + z < dist[v]) {
                        dist[v] = d + z;
                        heap.add(new long[] {dist[v], v});
                    }
                }
            }
            long price = dist[goal];
            if (price >= INF) return -1;
            total += price;
        }
        return total;
    }
}
