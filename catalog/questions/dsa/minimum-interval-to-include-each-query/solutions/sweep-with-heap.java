class Solution {
    public int[] minInterval(int[][] intervals, int[] queries) {
        int[][] byStart = intervals.clone();
        Arrays.sort(byStart, (a, b) -> Integer.compare(a[0], b[0]));
        Integer[] order = new Integer[queries.length];
        for (int i = 0; i < order.length; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(queries[a], queries[b]));
        // {size, right} of the intervals that have started by the current query, smallest size on top.
        PriorityQueue<int[]> open = new PriorityQueue<>((a, b) ->
                a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int[] answers = new int[queries.length];
        Arrays.fill(answers, -1);
        int p = 0;
        for (int i : order) {
            int q = queries[i];
            while (p < byStart.length && byStart[p][0] <= q) {
                int left = byStart[p][0], right = byStart[p][1];
                open.add(new int[]{right - left + 1, right});
                p++;
            }
            while (!open.isEmpty() && open.peek()[1] < q) open.poll();
            if (!open.isEmpty()) answers[i] = open.peek()[0];
        }
        return answers;
    }
}
