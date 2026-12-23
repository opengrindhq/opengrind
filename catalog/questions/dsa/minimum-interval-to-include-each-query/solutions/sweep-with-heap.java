class Solution {
    public int[] minInterval(int[][] intervals, int[] queries) {
        int[][] byStart = intervals.clone();
        Arrays.sort(byStart, (a, b) -> Integer.compare(a[0], b[0]));
        Integer[] order = new Integer[queries.length];
        for (int i = 0; i < order.length; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(queries[a], queries[b]));
        // {size, right} of the intervals that have started by the current query, smallest size on top.
        PriorityQueue<int[]> openHeap = new PriorityQueue<>((a, b) ->
                a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int[] answers = new int[queries.length];
        Arrays.fill(answers, -1);
        int p = 0;
        for (int i : order) {
            int q = queries[i];
            while (p < byStart.length && byStart[p][0] <= q) {
                int left = byStart[p][0], right = byStart[p][1];
                int size = right - left + 1;
                openHeap.add(new int[]{size, right});
                p++;
            }
            // An interval that ended before q cannot contain any later query, so drop it.
            while (!openHeap.isEmpty() && openHeap.peek()[1] < q) openHeap.poll();
            if (!openHeap.isEmpty()) {
                int smallest = openHeap.peek()[0];
                answers[i] = smallest;
            }
        }
        return answers;
    }
}
