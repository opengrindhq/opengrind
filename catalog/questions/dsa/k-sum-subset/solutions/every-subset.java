class Solution {
    public int maxSubsetSum(int[] arr, int k) {
        long best = 0;
        int n = arr.length;
        for (long mask = 0; mask < (1L << n); mask++) {
            long total = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) total += arr[i];
            }
            if (total <= k && total > best) best = total;
        }
        return (int) best;
    }
}
