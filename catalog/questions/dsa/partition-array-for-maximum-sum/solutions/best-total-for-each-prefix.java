class Solution {
    public long maxSumAfterPartitioning(int[] arr, int k) {
        int n = arr.length;
        long[] best = new long[n + 1];  // best[i]: the largest total for the first i elements
        for (int i = 1; i <= n; i++) {
            long biggest = 0;
            // The last piece ends at i. Grow it one element to the left at a time.
            for (int length = 1; length <= Math.min(k, i); length++) {
                int start = i - length;
                biggest = Math.max(biggest, arr[start]);
                long piece = length * biggest;
                long before = best[start];
                long total = before + piece;
                best[i] = Math.max(best[i], total);
            }
        }
        return best[n];
    }
}
