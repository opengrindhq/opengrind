class Solution {
    public int maxSizeSlices(int[] slices) {
        final long NEG = Long.MIN_VALUE / 4;
        int picks = slices.length / 3;
        int length = slices.length - 1; // each row leaves one slice out
        long answer = 0;
        // The first and last slices touch, so you never get both. Solve the row that starts at slice 0
        // and leaves out the last slice, then the row that starts at slice 1 and leaves out the first.
        for (int first = 0; first <= 1; first++) {
            // best[i][j]: the most from the row's first i slices with j of them taken, no two of them touching.
            long[][] best = new long[length + 1][picks + 1];
            for (int i = 0; i <= length; i++) {
                Arrays.fill(best[i], NEG);
                best[i][0] = 0;
            }
            for (int i = 1; i <= length; i++) {
                int at = first + i - 1;
                int size = slices[at];
                for (int j = 1; j <= picks; j++) {
                    long skip = best[i - 1][j];
                    long before = best[Math.max(i - 2, 0)][j - 1];
                    long take = before + size;
                    best[i][j] = Math.max(skip, take);
                }
            }
            answer = Math.max(answer, best[length][picks]);
        }
        return (int) answer;
    }
}
