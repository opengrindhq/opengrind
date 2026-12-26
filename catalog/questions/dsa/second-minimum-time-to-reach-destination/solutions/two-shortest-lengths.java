class Solution {
    public int secondMinimum(int n, int[][] edges, int time, int change) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) {
            adj.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        // Fewest roads to each intersection, and the next larger road count that also reaches it.
        int[] first = new int[n + 1];
        int[] second = new int[n + 1];
        Arrays.fill(first, -1);
        Arrays.fill(second, -1);
        first[1] = 0;
        Deque<int[]> queue = new ArrayDeque<>();
        queue.add(new int[]{1, 0});
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int u = cur[0], d = cur[1];
            for (int v : adj.get(u)) {
                int nd = d + 1;
                if (first[v] == -1) {
                    first[v] = nd;
                    queue.add(new int[]{v, nd});
                } else if (second[v] == -1 && nd > first[v]) {
                    second[v] = nd;
                    queue.add(new int[]{v, nd});
                }
            }
        }
        // The lights depend only on how many roads have been crossed, so walk that many roads.
        long t = 0;
        for (int road = 1; road <= second[n]; road++) {
            long phase = t / change;
            long leave = phase % 2 == 0 ? t : (phase + 1) * change;  // an odd phase is red: wait for green
            t = leave + time;
        }
        return (int) t;
    }
}
