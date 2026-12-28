class Solution {
    private static final long MOD = 1_000_000_007L;

    public int waysToReachGoal(String path, int start, int goal, int limit) {
        int width = limit + 1;
        long[] count = new long[width]; // count[p]: distinct move lists so far that end on spot p
        count[start] = 1; // the empty move list
        long[][] before = new long[2][width]; // per letter: the counts just before it was last read
        for (int i = 0; i < path.length(); i++) {
            char letter = path.charAt(i);
            int k = letter == 'r' ? 1 : 0;
            int step = letter == 'r' ? 1 : -1;
            long[] moved = shifted(count, step, width); // every list so far, with this letter on the end
            long[] earlier = before[k];
            long[] repeats = shifted(earlier, step, width); // the ones this letter already made last time
            before[k] = count;
            long[] next = new long[width];
            for (int p = 0; p < width; p++) {
                long fresh = (moved[p] - repeats[p] + MOD) % MOD;
                next[p] = (count[p] + fresh) % MOD;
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
