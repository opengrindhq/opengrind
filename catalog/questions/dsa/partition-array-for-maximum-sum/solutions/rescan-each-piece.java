class Solution {
    public long maxSumAfterPartitioning(int[] arr, int k) {
        int n = arr.length;
        long[] best = new long[n + 1];  // best[i]: the largest total for the first i elements
        for (int i = 1; i <= n; i++) {
            for (int length = 1; length <= Math.min(k, i); length++) {
                int start = i - length;
                // Find the piece's largest value by reading all of it again.
                long biggest = 0;
                for (int t = start; t < i; t++) {
                    if (arr[t] > biggest) {
                        biggest = arr[t];
                    }
                }
                long piece = length * biggest;
                long before = best[start];
                long total = before + piece;
                best[i] = Math.max(best[i], total);
            }
        }
        return best[n];
    }
}
