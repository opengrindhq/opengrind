class Solution {
    public int edgeScore(int[] edges) {
        long[] score = new long[edges.length];
        for (int label = 0; label < edges.length; label++) score[edges[label]] += label;
        int best = 0;
        for (int node = 1; node < edges.length; node++) {
            if (score[node] > score[best]) best = node;
        }
        return best;
    }
}
