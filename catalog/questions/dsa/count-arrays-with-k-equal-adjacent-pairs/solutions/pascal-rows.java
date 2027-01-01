class Solution {
    public int countGoodArrays(int n, int m, int k) {
        final long MOD = 1_000_000_007L;
        long fills = m;
        for (int i = 0; i < n - 1 - k; i++) fills = fills * (m - 1) % MOD;
        // row[copies]: the ways to choose that many copying positions out of the spots so far.
        long[] row = {1};
        for (int spots = 1; spots < n; spots++) {
            long[] grown = new long[Math.min(spots, k) + 1];
            for (int copies = 0; copies < grown.length; copies++) {
                long ifChanges = copies < spots ? row[copies] : 0;
                long ifCopies = copies > 0 ? row[copies - 1] : 0;
                long shapes = (ifChanges + ifCopies) % MOD;
                grown[copies] = shapes;
            }
            row = grown;
        }
        return (int) (row[k] * fills % MOD);
    }
}
