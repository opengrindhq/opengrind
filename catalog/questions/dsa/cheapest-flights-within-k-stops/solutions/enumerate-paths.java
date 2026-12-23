class Solution {
    private List<List<int[]>> graph;
    private boolean[] onPath;
    private int dst;
    private int maxFlights;
    private int best;

    public int findCheapestPrice(int n, int[][] flights, int src, int dst, int k) {
        graph = new ArrayList<>();
        for (int city = 0; city < n; city++) graph.add(new ArrayList<>());
        for (int[] f : flights) graph.get(f[0]).add(new int[] {f[1], f[2]});
        this.dst = dst;
        maxFlights = k + 1;  // k stops on the way, then the flight that lands at dst
        best = -1;
        onPath = new boolean[n];
        onPath[src] = true;
        walk(src, 0, 0);
        return best;
    }

    private void walk(int node, int cost, int used) {
        if (node == dst) {
            if (best == -1 || cost < best) best = cost;
            return;
        }
        if (used == maxFlights) return;
        for (int[] flight : graph.get(node)) {
            int nxt = flight[0], price = flight[1];
            if (!onPath[nxt]) {
                onPath[nxt] = true;
                walk(nxt, cost + price, used + 1);
                onPath[nxt] = false;
            }
        }
    }
}
