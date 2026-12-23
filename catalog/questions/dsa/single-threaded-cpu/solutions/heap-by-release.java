class Solution {
    public int[] getOrder(int[][] tasks) {
        int n = tasks.length;
        Integer[] byRelease = new Integer[n];
        for (int i = 0; i < n; i++) byRelease[i] = i;
        Arrays.sort(byRelease, (a, b) -> Integer.compare(tasks[a][0], tasks[b][0]));
        // Entries are {duration, number}: shortest first, lowest number on a tie.
        PriorityQueue<int[]> ready = new PriorityQueue<>((a, b) ->
            a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int[] result = new int[n];
        int filled = 0;
        long clock = 0;
        int pos = 0;
        while (pos < n || !ready.isEmpty()) {
            // Nobody is waiting: jump to the next release.
            if (ready.isEmpty() && tasks[byRelease[pos]][0] > clock) clock = tasks[byRelease[pos]][0];
            while (pos < n && tasks[byRelease[pos]][0] <= clock) {
                int i = byRelease[pos++];
                ready.add(new int[]{tasks[i][1], i});
            }
            int[] next = ready.poll();
            int duration = next[0], task = next[1];
            result[filled++] = task;
            long start = clock;
            clock = start + duration;
        }
        return result;
    }
}
