class Solution {
    public int edgeScore(int[] edges) {
        int best = 0;
        long bestScore = -1;
        for (int node = 0; node < edges.length; node++) {
            long total = 0;
            for (int label = 0; label < edges.length; label++) {
                int target = edges[label];
                if (target == node) total += label;
            }
            if (total > bestScore) {
                best = node;
                bestScore = total;
            }
        }
        return best;
    }
}
