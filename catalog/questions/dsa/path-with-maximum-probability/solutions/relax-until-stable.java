class Solution {
    public double maxProbability(int n, int[][] edges, double[] succProb, int startNode, int endNode) {
        double[] best = new double[n];
        best[startNode] = 1.0;
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int i = 0; i < edges.length; i++) {
                int a = edges[i][0], b = edges[i][1];
                double p = succProb[i];
                if (best[a] * p > best[b]) {
                    best[b] = best[a] * p;
                    changed = true;
                }
                if (best[b] * p > best[a]) {
                    best[a] = best[b] * p;
                    changed = true;
                }
            }
        }
        return best[endNode];
    }
}
