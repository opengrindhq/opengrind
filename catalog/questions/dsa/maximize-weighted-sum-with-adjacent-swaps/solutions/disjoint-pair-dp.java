class Solution {
    public long maxWeightedSum(int[] arr) {
        int n = arr.length;
        long total = 0;
        for (int i = 0; i < n; i++) total += (long) arr[i] * (i + 1);
        long[] gain = new long[n + 1];
        for (int k = 2; k <= n; k++) {
            long swap = Math.max(0, (long) arr[k - 2] - arr[k - 1]);
            gain[k] = Math.max(gain[k - 1], gain[k - 2] + swap);
        }
        return total + gain[n];
    }
}
