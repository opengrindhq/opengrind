class Solution {
    public int maxTwoEvents(int[][] events) {
        int[][] sorted = events.clone();
        Arrays.sort(sorted, (a, b) -> Integer.compare(a[0], b[0]));
        int n = sorted.length;
        int[] starts = new int[n];
        for (int i = 0; i < n; i++) starts[i] = sorted[i][0];

        // best[i] is the largest value among events i and later in the sorted list.
        int[] best = new int[n + 1];
        for (int i = n - 1; i >= 0; i--) best[i] = Math.max(best[i + 1], sorted[i][2]);

        int answer = best[0];
        for (int i = 0; i < n; i++) {
            // First event that starts strictly after this one ends.
            int nxt = firstStartAfter(starts, sorted[i][1]);
            answer = Math.max(answer, sorted[i][2] + best[nxt]);
        }
        return answer;
    }

    private int firstStartAfter(int[] starts, int time) {
        int lo = 0, hi = starts.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (starts[mid] <= time) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
