class Solution {
    public int maxSizeSlices(int[] slices) {
        int picks = slices.length / 3;
        int[] withoutLast = Arrays.copyOfRange(slices, 0, slices.length - 1);
        int[] withoutFirst = Arrays.copyOfRange(slices, 1, slices.length);
        return (int) Math.max(bestRow(withoutLast, picks), bestRow(withoutFirst, picks));
    }

    private long bestRow(int[] values, int picks) {
        final long NEG = Long.MIN_VALUE / 4;
        int len = values.length;
        long[][] best = new long[len + 1][picks + 1];
        for (int i = 0; i <= len; i++) {
            Arrays.fill(best[i], NEG);
            best[i][0] = 0;
        }
        for (int i = 1; i <= len; i++) {
            for (int j = 1; j <= picks; j++) {
                long skip = best[i - 1][j];
                long take = best[Math.max(i - 2, 0)][j - 1] + values[i - 1];
                best[i][j] = Math.max(skip, take);
            }
        }
        return best[len][picks];
    }
}
