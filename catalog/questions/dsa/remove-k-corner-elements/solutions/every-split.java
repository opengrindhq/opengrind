class Solution {
    public long maxRemainingSum(int[] arr, int k) {
        int n = arr.length;
        int keep = n - k;
        long best = 0;
        for (int fromFront = 0; fromFront <= k; fromFront++) {
            int fromBack = k - fromFront;
            int firstBack = fromFront + keep;  // the first element removed from the back
            long total = 0;
            for (int i = fromFront; i < firstBack; i++) total += arr[i];
            best = Math.max(best, total);
        }
        return best;
    }
}
