class Solution {
    public long minWindowSum(int[] arr, int k) {
        long total = 0;
        for (int i = 0; i < k; i++) total += arr[i];
        long best = total;
        for (int i = k; i < arr.length; i++) {
            total += arr[i] - arr[i - k];
            best = Math.min(best, total);
        }
        return best;
    }
}
