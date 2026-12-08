class Solution {
    // totals[i]: the largest sum of a row that never drops up to position i, with each tower under its limit.
    private static long[] risingTotals(int[] heights) {
        int n = heights.length;
        long[] totals = new long[n];
        long[] stackH = new long[n];  // heights on the stack, tallest on top
        long[] stackC = new long[n];  // towers each stacked height now covers
        int top = 0;
        long total = 0;
        for (int i = 0; i < n; i++) {
            long h = heights[i], covered = 1;
            // Towers that stand taller than the new limit must come down to it.
            while (top > 0 && stackH[top - 1] >= h) {
                top--;
                total -= stackH[top] * stackC[top];
                covered += stackC[top];
            }
            stackH[top] = h;
            stackC[top] = covered;
            top++;
            total += h * covered;
            totals[i] = total;
        }
        return totals;
    }

    public long maxMountainSum(int[] maxHeights) {
        int n = maxHeights.length;
        long[] left = risingTotals(maxHeights);
        int[] reversed = new int[n];
        for (int i = 0; i < n; i++) reversed[i] = maxHeights[n - 1 - i];
        long[] right = risingTotals(reversed);
        long best = 0;
        for (int i = 0; i < n; i++) {
            best = Math.max(best, left[i] + right[n - 1 - i] - maxHeights[i]);
        }
        return best;
    }
}
