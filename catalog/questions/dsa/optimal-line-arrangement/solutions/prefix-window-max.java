class Solution {
    public int maxScore(int[] lengths, int k, int m) {
        int n = lengths.length;
        // The row of words start..end-1 is offset[end] - offset[start] - 1 wide.
        long[] offset = new long[n + 1];
        for (int i = 0; i < n; i++) offset[i + 1] = offset[i] + lengths[i] + 1;
        int[] best = new int[n + 1];  // best[i]: the best score for the first i words, the ones before word i
        int[] loose = new int[n + 1];  // starts of rows that score -1, highest best first
        int[] snug = new int[n + 1];  // starts of rows that score +1, highest best first
        int looseHead = 0, looseTail = 0, snugHead = 0, snugTail = 0;
        int firstFit = 0, lastSnug = -1, turning = 0;
        for (int end = 1; end <= n; end++) {
            int newest = end - 1;  // the row that holds only its last word
            long limit = offset[end] - 1 - k;  // a start with a smaller offset makes the row too wide
            while (offset[firstFit] < limit) firstFit++;
            while (lastSnug + 1 <= newest && offset[lastSnug + 1] <= limit + m) lastSnug++;

            while (looseTail > looseHead && best[loose[looseTail - 1]] <= best[newest]) {
                looseTail--;  // no higher, and it stops being loose sooner
            }
            loose[looseTail++] = newest;
            int firstLoose = Math.max(firstFit, lastSnug + 1);
            while (looseTail > looseHead && loose[looseHead] < firstLoose) looseHead++;

            while (turning <= lastSnug) {
                while (snugTail > snugHead && best[snug[snugTail - 1]] <= best[turning]) {
                    snugTail--;  // no higher, and it gets too wide sooner
                }
                snug[snugTail++] = turning;
                turning++;
            }
            while (snugTail > snugHead && snug[snugHead] < firstFit) snugHead++;

            int fromLoose = looseTail > looseHead ? best[loose[looseHead]] - 1 : Integer.MIN_VALUE;
            int fromSnug = snugTail > snugHead ? best[snug[snugHead]] + 1 : Integer.MIN_VALUE;
            best[end] = Math.max(fromLoose, fromSnug);
        }
        return best[n];
    }
}
