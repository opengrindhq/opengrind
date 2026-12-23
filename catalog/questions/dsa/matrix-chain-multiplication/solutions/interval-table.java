class Solution {
    public int minMultiplications(int[] dims) {
        int count = dims.length - 1;
        // best[i][j]: the cheapest way to multiply matrices i through j. One matrix alone costs 0.
        long[][] best = new long[count][count];
        for (int span = 2; span <= count; span++) {
            for (int i = 0; i + span - 1 < count; i++) {
                int j = i + span - 1;
                long cheapest = Long.MAX_VALUE;
                for (int k = i; k < j; k++) {
                    // The last join comes after matrix k. The two sides share the size dims[k + 1].
                    long before = best[i][k];
                    long after = best[k + 1][j];
                    long rows = dims[i];
                    long shared = dims[k + 1];
                    long cols = dims[j + 1];
                    long join = rows * shared * cols;
                    long total = before + after + join;
                    cheapest = Math.min(cheapest, total);
                }
                best[i][j] = cheapest;
            }
        }
        return (int) best[0][count - 1];
    }
}
