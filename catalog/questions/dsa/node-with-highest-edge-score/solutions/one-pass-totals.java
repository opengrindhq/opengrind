class Solution {
    public int edgeScore(int[] edges) {
        long[] score = new long[edges.length];
        for (int label = 0; label < edges.length; label++) {
            int target = edges[label];
            score[target] += label;
        }
        int best = 0;
        for (int node = 1; node < edges.length; node++) {
            long top = score[best];
            if (score[node] > top) best = node;
        }
        return best;
    }
}
