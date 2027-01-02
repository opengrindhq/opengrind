import java.util.ArrayList;
import java.util.List;

class Solution {
    public int maxEdgeAfterRemoval(int node_count, int[] from_nodes, int[] to_nodes, int[] weights, int removed) {
        List<List<int[]>> links = new ArrayList<>();  // links.get(a) holds {b, w} for every edge a - b
        for (int node = 0; node < node_count; node++) links.add(new ArrayList<>());
        for (int i = 0; i < weights.length; i++) {
            int u = from_nodes[i], v = to_nodes[i], w = weights[i];
            links.get(u).add(new int[] {v, w});
            links.get(v).add(new int[] {u, w});
        }

        int best = 0;
        for (int node = 0; node < node_count; node++) {
            if (node == removed) continue;
            for (int[] link : links.get(node)) {
                int other = link[0], w = link[1];
                if (other != removed) best = Math.max(best, w);
            }
        }
        return best;
    }
}
