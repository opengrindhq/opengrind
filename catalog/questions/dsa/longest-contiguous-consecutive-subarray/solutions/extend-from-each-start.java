class Solution {
    public int longestConsecutiveSubarray(int[] arr) {
        int n = arr.length;
        int best = 0;
        for (int i = 0; i < n; i++) {
            int lo = arr[i], hi = arr[i];
            for (int j = i; j < n; j++) {
                lo = Math.min(lo, arr[j]);
                hi = Math.max(hi, arr[j]);
                if (hi - lo == j - i) best = Math.max(best, j - i + 1);
            }
        }
        return best;
    }
}
