class Solution {
    public int maxEdgeAfterRemoval(int node_count, int[] from_nodes, int[] to_nodes, int[] weights, int removed) {
        int best = 0;
        for (int i = 0; i < weights.length; i++) {
            if (from_nodes[i] != removed && to_nodes[i] != removed) best = Math.max(best, weights[i]);
        }
        return best;
    }
}
