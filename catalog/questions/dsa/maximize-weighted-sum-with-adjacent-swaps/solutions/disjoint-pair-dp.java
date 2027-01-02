class Solution {
    public long maxWeightedSum(int[] arr) {
        int n = arr.length;
        long total = 0;
        for (int i = 0; i < n; i++) total += (long) arr[i] * (i + 1);
        // gain[k]: the largest gain from swaps among the first k values
        long[] gain = new long[n + 1];
        for (int k = 2; k <= n; k++) {
            long before = arr[k - 2], value = arr[k - 1];
            long change = before - value;  // what swapping the last two adds
            long rest = gain[k - 2];  // that swap uses both of them
            long swap = rest + Math.max(0, change);
            long leave = gain[k - 1];
            gain[k] = Math.max(leave, swap);
        }
        return total + gain[n];
    }
}
