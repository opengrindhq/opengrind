class Solution {
    public int minMaxWeight(int n, int[][] edges, int threshold) {
        List<List<int[]>> reverse = new ArrayList<>();
        for (int i = 0; i < n; i++) reverse.add(new ArrayList<>());
        for (int[] e : edges) reverse.get(e[1]).add(new int[]{e[0], e[2]});
        final int INF = Integer.MAX_VALUE;
        int[] best = new int[n];
        Arrays.fill(best, INF);
        best[0] = 0;
        PriorityQueue<int[]> heap = new PriorityQueue<>((x, y) -> Integer.compare(x[0], y[0]));
        heap.add(new int[]{0, 0});
        while (!heap.isEmpty()) {
            int[] top = heap.poll();
            int cost = top[0], node = top[1];
            if (cost > best[node]) continue;
            for (int[] edge : reverse.get(node)) {
                int prev = edge[0], w = edge[1];
                int cand = Math.max(cost, w);
                if (cand < best[prev]) {
                    best[prev] = cand;
                    heap.add(new int[]{cand, prev});
                }
            }
        }
        int worst = 0;
        for (int b : best) worst = Math.max(worst, b);
        return worst == INF ? -1 : worst;
    }
}
