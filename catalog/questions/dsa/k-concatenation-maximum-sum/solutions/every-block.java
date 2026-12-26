class Solution {
    private static final long MOD = 1_000_000_007L;

    public int kConcatenationMaxSum(int[] arr, int k) {
        int[] values = new int[arr.length * k];
        for (int i = 0; i < values.length; i++) {
            values[i] = arr[i % arr.length];
        }
        long best = 0; // the empty block
        for (int start = 0; start < values.length; start++) {
            long total = 0;
            long fromHere = 0; // largest sum of a block from this start, the empty block included
            for (int end = start; end < values.length; end++) {
                total += values[end];
                fromHere = Math.max(fromHere, total);
            }
            best = Math.max(best, fromHere);
        }
        return (int) (best % MOD);
    }
}
