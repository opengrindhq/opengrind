class Solution {
    public int minCostCover(int n, int[][] orders) {
        List<List<int[]>> starts = new ArrayList<>();
        for (int i = 0; i < n; i++) starts.add(new ArrayList<>());
        for (int[] o : orders) starts.get(o[0]).add(new int[]{o[2], o[1]});
        long[] best = new long[n + 1];
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        for (int k = 1; k <= n; k++) {
            int pos = k - 1;
            for (int[] s : starts.get(pos)) heap.add(new long[]{best[pos] + s[0], s[1]});
            while (heap.peek()[1] < pos) heap.poll();
            best[k] = heap.peek()[0];
        }
        return (int) best[n];
    }
}
