class Solution {
    public int maxTwoEvents(int[][] events) {
        int[][] byStart = events.clone();
        Arrays.sort(byStart, (a, b) -> Integer.compare(a[0], b[0]));
        int n = byStart.length;
        int[] starts = new int[n];
        for (int i = 0; i < n; i++) starts[i] = byStart[i][0];

        // best[i] is the largest value among events i and later in the sorted list.
        int[] best = new int[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            int value = byStart[i][2];
            int later = best[i + 1];
            best[i] = Math.max(value, later);
        }

        int answer = best[0];
        for (int i = 0; i < n; i++) {
            int end = byStart[i][1], value = byStart[i][2];
            // First event that starts strictly after this one ends.
            int nxt = firstStartAfter(starts, end);
            int later = best[nxt];
            int total = value + later;
            answer = Math.max(answer, total);
        }
        return answer;
    }

    private int firstStartAfter(int[] starts, int end) {
        int lo = 0, hi = starts.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (starts[mid] <= end) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
