class Solution {
    public long minOperations(int[][] queries) {
        long[] starts = new long[20];
        starts[0] = 1;
        for (int k = 1; k < 20; k++) starts[k] = starts[k - 1] * 4;
        long[] before = new long[21];
        for (int d = 1; d < 20; d++) before[d + 1] = before[d] + d * (starts[d] - starts[d - 1]);

        long answer = 0;
        for (int[] q : queries) {
            long digits = digitTotal(q[1], starts, before) - digitTotal(q[0] - 1, starts, before);
            answer += (digits + 1) / 2;
        }
        return answer;
    }

    private long digitTotal(long x, long[] starts, long[] before) {
        if (x == 0) return 0;
        int d = 0;
        while (d < 20 && starts[d] <= x) d++;
        return before[d] + d * (x - starts[d - 1] + 1);
    }
}
