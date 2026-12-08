class Solution {
    public double maxProbability(int n, int[][] edges, double[] succProb, int startNode, int endNode) {
        List<List<double[]>> graph = new ArrayList<>();
        for (int i = 0; i < n; i++) graph.add(new ArrayList<>());
        for (int i = 0; i < edges.length; i++) {
            graph.get(edges[i][0]).add(new double[]{edges[i][1], succProb[i]});
            graph.get(edges[i][1]).add(new double[]{edges[i][0], succProb[i]});
        }
        double[] best = new double[n];
        best[startNode] = 1.0;
        PriorityQueue<double[]> heap = new PriorityQueue<>((x, y) -> Double.compare(y[0], x[0]));
        heap.add(new double[]{1.0, startNode});
        while (!heap.isEmpty()) {
            double[] top = heap.poll();
            double chance = top[0];
            int node = (int) top[1];
            if (node == endNode) return chance;
            if (chance < best[node]) continue;
            for (double[] edge : graph.get(node)) {
                int neighbour = (int) edge[0];
                double candidate = chance * edge[1];
                if (candidate > best[neighbour]) {
                    best[neighbour] = candidate;
                    heap.add(new double[]{candidate, neighbour});
                }
            }
        }
        return 0.0;
    }
}
