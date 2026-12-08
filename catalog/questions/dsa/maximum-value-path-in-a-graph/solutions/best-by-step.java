class Solution {
    public long maxValuePath(int[] values, int[][] edges, int k) {
        int n = values.length;
        final long NONE = Long.MIN_VALUE;
        List<List<Integer>> incoming = new ArrayList<>();
        for (int i = 0; i < n; i++) incoming.add(new ArrayList<>());
        for (int[] e : edges) incoming.get(e[1]).add(e[0]);
        long[] bestEnd = new long[n];
        long answer = Long.MIN_VALUE;
        for (int i = 0; i < n; i++) {
            bestEnd[i] = values[i];
            answer = Math.max(answer, values[i]);
        }
        for (int step = 0; step < k; step++) {
            long[] nextEnd = new long[n];
            Arrays.fill(nextEnd, NONE);
            for (int v = 0; v < n; v++) {
                long bestIn = NONE;
                for (int u : incoming.get(v))
                    if (bestEnd[u] != NONE) bestIn = Math.max(bestIn, bestEnd[u]);
                if (bestIn != NONE) {
                    nextEnd[v] = values[v] + bestIn;
                    answer = Math.max(answer, nextEnd[v]);
                }
            }
            bestEnd = nextEnd;
        }
        return answer;
    }
}
