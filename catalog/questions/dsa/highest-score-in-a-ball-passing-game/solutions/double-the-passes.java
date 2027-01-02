class Solution {
    public long getMaxFunctionValue(int[] receiver, long k) {
        int n = receiver.length;
        long holders = k + 1;
        int[] jump = receiver.clone();
        long[] span = new long[n];
        int[] pos = new int[n];
        long[] score = new long[n];
        for (int v = 0; v < n; v++) {
            span[v] = v;
            pos[v] = v;
        }
        for (int bit = 0; (holders >> bit) > 0; bit++) {
            long digit = (holders >> bit) & 1;
            if (digit == 1) {
                for (int s = 0; s < n; s++) {
                    score[s] += span[pos[s]];
                    pos[s] = jump[pos[s]];
                }
            }
            if ((holders >> (bit + 1)) > 0) {
                long[] nextSpan = new long[n];
                int[] nextJump = new int[n];
                for (int u = 0; u < n; u++) {
                    nextSpan[u] = span[u] + span[jump[u]];
                    nextJump[u] = jump[jump[u]];
                }
                span = nextSpan;
                jump = nextJump;
            }
        }
        long best = 0;
        for (long s : score) {
            best = Math.max(best, s);
        }
        return best;
    }
}
