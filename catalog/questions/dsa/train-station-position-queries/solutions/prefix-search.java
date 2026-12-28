class Solution {
    public int[] stationAtMinutes(int[] dwell, long[] queries) {
        int n = dwell.length;
        int[] stations = new int[2 * n];     // the stops of one loop: out, then back
        long[] starts = new long[2 * n + 1]; // starts[i] is the minute stop i begins
        for (int i = 0; i < 2 * n; i++) {
            int station = i < n ? i + 1 : 2 * n - i;
            long start = starts[i];
            int wait = dwell[station - 1];
            stations[i] = station;
            starts[i + 1] = start + wait; // the next stop begins when this one ends
        }
        long loop = starts[2 * n];

        int[] answers = new int[queries.length];
        for (int j = 0; j < queries.length; j++) {
            long t = queries[j] % loop; // the minute within its loop
            // Stop lo begins at or before minute t. Every stop after hi begins later than t.
            int lo = 0, hi = 2 * n;
            while (lo < hi) {
                int mid = (lo + hi + 1) / 2;
                if (starts[mid] <= t) lo = mid;
                else hi = mid - 1;
            }
            answers[j] = stations[lo];
        }
        return answers;
    }
}
