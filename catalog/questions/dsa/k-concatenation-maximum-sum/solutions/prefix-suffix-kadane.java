class Solution {
    private static final long MOD = 1_000_000_007L;

    public int kConcatenationMaxSum(int[] arr, int k) {
        if (k == 1) {
            return (int) (bestBlock(arr) % MOD);
        }
        long total = 0, prefix = 0, bestPrefix = 0;
        for (int x : arr) {
            total += x;
            prefix += x;
            bestPrefix = Math.max(bestPrefix, prefix);
        }
        long suffix = 0, bestSuffix = 0;
        for (int i = arr.length - 1; i >= 0; i--) {
            suffix += arr[i];
            bestSuffix = Math.max(bestSuffix, suffix);
        }
        long across = bestPrefix + bestSuffix + (k - 2L) * Math.max(total, 0);
        int[] twice = new int[2 * arr.length];
        for (int i = 0; i < twice.length; i++) {
            twice[i] = arr[i % arr.length];
        }
        return (int) (Math.max(bestBlock(twice), across) % MOD);
    }

    // Largest sum of a block, the empty block included.
    private static long bestBlock(int[] values) {
        long best = 0, current = 0;
        for (int x : values) {
            current = Math.max(0, current + x);
            best = Math.max(best, current);
        }
        return best;
    }
}
