class Solution {
    public int minMultiplications(int[] dims) {
        int count = dims.length - 1;
        long[][] best = new long[count][count];
        for (int span = 2; span <= count; span++) {
            for (int i = 0; i + span - 1 < count; i++) {
                int j = i + span - 1;
                long here = Long.MAX_VALUE;
                for (int k = i; k < j; k++) {
                    long cost = best[i][k] + best[k + 1][j]
                        + (long) dims[i] * dims[k + 1] * dims[j + 1];
                    here = Math.min(here, cost);
                }
                best[i][j] = here;
            }
        }
        return (int) best[0][count - 1];
    }
}
