class Solution {
    public int[] stationAtMinutes(int[] dwell, long[] queries) {
        int n = dwell.length;
        int[] stations = new int[2 * n];
        long[] starts = new long[2 * n + 1];
        for (int i = 0; i < 2 * n; i++) {
            int idx = i < n ? i : 2 * n - 1 - i;
            stations[i] = idx + 1;
            starts[i + 1] = starts[i] + dwell[idx];
        }
        long loop = starts[2 * n];
        int[] answers = new int[queries.length];
        for (int k = 0; k < queries.length; k++) {
            long t = queries[k] % loop;
            int lo = 0, hi = 2 * n;
            while (lo < hi) {
                int mid = (lo + hi + 1) / 2;
                if (starts[mid] <= t) lo = mid; else hi = mid - 1;
            }
            answers[k] = stations[lo];
        }
        return answers;
    }
}
