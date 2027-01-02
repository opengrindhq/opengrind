class Solution {
    public int minWastedSpace(int[] packages, int[][] boxes) {
        final long MOD = 1_000_000_007L;
        long best = -1;  // -1: no supplier holds every package yet
        for (int[] sizes : boxes) {
            long waste = 0;
            for (int size : packages) {
                int chosen = -1;  // the smallest box of this supplier that holds the package
                for (int box : sizes) {
                    if (box >= size && (chosen == -1 || box < chosen)) chosen = box;
                }
                if (chosen == -1) {
                    waste = -1;  // no box holds this package, so the supplier is out
                    break;
                }
                int gap = chosen - size;
                waste += gap;
            }
            if (waste != -1 && (best == -1 || waste < best)) best = waste;
        }
        return best == -1 ? -1 : (int) (best % MOD);
    }
}
