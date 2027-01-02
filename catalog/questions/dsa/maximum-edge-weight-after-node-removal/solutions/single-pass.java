class Solution {
    public int maxEdgeAfterRemoval(int node_count, int[] from_nodes, int[] to_nodes, int[] weights, int removed) {
        int best = 0;
        for (int i = 0; i < weights.length; i++) {
            int u = from_nodes[i], v = to_nodes[i], w = weights[i];
            boolean gone = u == removed || v == removed;  // the removed node can be either end
            if (!gone) best = Math.max(best, w);
        }
        return best;
    }
}
