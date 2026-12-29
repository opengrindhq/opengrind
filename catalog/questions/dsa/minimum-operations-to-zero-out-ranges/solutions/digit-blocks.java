class Solution {
    public long minOperations(int[][] queries) {
        // starts[d - 1] is the smallest number that needs d divisions.
        long[] starts = new long[20];
        starts[0] = 1;
        for (int k = 1; k < 20; k++) starts[k] = starts[k - 1] * 4;
        // before[d] is the total for all the numbers that need fewer than d divisions.
        long[] before = new long[21];
        for (int d = 1; d < 20; d++) before[d + 1] = before[d] + d * (starts[d] - starts[d - 1]);

        long answer = 0;
        for (int[] q : queries) {
            long upToHigh = totalUpTo(q[1], starts, before);
            long beforeLow = totalUpTo(q[0] - 1, starts, before);
            long divisions = upToHigh - beforeLow;
            long operations = (divisions + 1) / 2;
            answer += operations;
        }
        return answer;
    }

    private long totalUpTo(long x, long[] starts, long[] before) {
        if (x == 0) return 0;
        int d = 0;
        while (d < 20 && starts[d] <= x) d++;  // x needs d divisions
        long below = starts[d - 1] - 1;  // the last number that needs fewer
        long whole = before[d];
        long count = x - below;
        long part = count * d;
        long total = whole + part;
        return total;
    }
}
