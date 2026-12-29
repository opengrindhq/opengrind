class Solution {
    public int minCostCover(int n, int[][] orders) {
        List<List<int[]>> starts = new ArrayList<>();
        for (int i = 0; i < n; i++) starts.add(new ArrayList<>());
        for (int[] order : orders) starts.get(order[0]).add(new int[]{order[2], order[1]});
        long[] best = new long[n + 1]; // best[k]: the cheapest way to serve the first k dishes
        // {total, right} of the orders that have started
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        for (int k = 1; k <= n; k++) {
            int dish = k - 1;
            for (int[] start : starts.get(dish)) {
                int cost = start[0], right = start[1];
                long total = best[dish] + cost;
                heap.add(new long[]{total, right});
            }
            // An order that ended before this dish can't serve it or any later one.
            while (heap.peek()[1] < dish) heap.poll();
            long cheapest = heap.peek()[0];
            best[k] = cheapest;
        }
        return (int) best[n];
    }
}
