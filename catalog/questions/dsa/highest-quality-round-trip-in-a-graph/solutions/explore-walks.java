class Solution {
    public int bestRoundTrip(int[] values, int[][] edges, int maxTime) {
        int n = values.length;
        List<List<int[]>> roads = new ArrayList<>();
        for (int i = 0; i < n; i++) roads.add(new ArrayList<>());
        for (int[] e : edges) {
            roads.get(e[0]).add(new int[]{e[1], e[2]});
            roads.get(e[1]).add(new int[]{e[0], e[2]});
        }
        int[] timesOnTrip = new int[n];
        timesOnTrip[0] = 1;
        int[] best = {values[0]};
        explore(0, 0, values[0], values, roads, timesOnTrip, maxTime, best);
        return best[0];
    }

    private void explore(int node, int spent, int quality, int[] values, List<List<int[]>> roads,
                         int[] timesOnTrip, int maxTime, int[] best) {
        if (node == 0) best[0] = Math.max(best[0], quality);
        int secondsLeft = maxTime - spent;
        for (int[] road : roads.get(node)) {
            int next = road[0], time = road[1];
            if (time > secondsLeft) continue;
            int gain = timesOnTrip[next] == 0 ? values[next] : 0;
            timesOnTrip[next]++;
            explore(next, spent + time, quality + gain, values, roads, timesOnTrip,
                    maxTime, best);
            timesOnTrip[next]--;
        }
    }
}
