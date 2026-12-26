class Solution {
    private static final long MOD = 1_000_000_007L;

    public int kConcatenationMaxSum(int[] arr, int k) {
        int n = arr.length;
        long best = 0, current = 0;
        for (int copy = 0; copy < k; copy++) {
            for (int place = 0; place < n; place++) {
                long grown = current + arr[place];
                current = Math.max(0, grown); // below zero: restart at the empty block
                best = Math.max(best, current);
            }
        }
        return (int) (best % MOD);
    }
}
