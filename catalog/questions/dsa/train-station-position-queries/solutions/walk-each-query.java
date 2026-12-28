class Solution {
    public int[] stationAtMinutes(int[] dwell, long[] queries) {
        int n = dwell.length;
        int[] stations = new int[2 * n]; // the stops of one loop: out, then back
        int[] waits = new int[2 * n];
        long loop = 0;
        for (int i = 0; i < 2 * n; i++) {
            stations[i] = i < n ? i + 1 : 2 * n - i;
            waits[i] = dwell[stations[i] - 1];
            loop += waits[i];
        }
        int[] answers = new int[queries.length];
        for (int j = 0; j < queries.length; j++) {
            long t = queries[j] % loop; // the minute within its loop
            long left = t;
            int k = 0;
            while (left >= waits[k]) { // stop k is over before minute t
                left -= waits[k];
                k++;
            }
            answers[j] = stations[k];
        }
        return answers;
    }
}
