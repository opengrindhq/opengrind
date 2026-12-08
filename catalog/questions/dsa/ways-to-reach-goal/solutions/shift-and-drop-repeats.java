class Solution {
    private static final long MOD = 1_000_000_007L;

    public int waysToReachGoal(String path, int start, int goal, int limit) {
        int width = limit + 1;
        long[] count = new long[width];
        count[start] = 1;
        long[][] before = new long[2][];
        for (int i = 0; i < path.length(); i++) {
            char letter = path.charAt(i);
            int k = letter == 'r' ? 1 : 0;
            int step = letter == 'r' ? 1 : -1;
            long[] gain = shifted(count, step, width);
            if (before[k] != null) {
                long[] old = shifted(before[k], step, width);
                for (int p = 0; p < width; p++) {
                    gain[p] = (gain[p] - old[p] + MOD) % MOD;
                }
            }
            before[k] = count;
            long[] next = new long[width];
            for (int p = 0; p < width; p++) {
                next[p] = (count[p] + gain[p]) % MOD;
            }
            count = next;
        }
        return (int) count[goal];
    }

    private static long[] shifted(long[] values, int step, int width) {
        long[] out = new long[width];
        for (int p = 0; p < width; p++) {
            int q = p + step;
            if (q >= 0 && q < width) out[q] = values[p];
        }
        return out;
    }
}
