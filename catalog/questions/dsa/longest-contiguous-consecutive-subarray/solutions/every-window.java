class Solution {
    public int longestConsecutiveSubarray(int[] arr) {
        int n = arr.length;
        int best = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i; j < n; j++) {
                int lo = arr[i], hi = arr[i];
                for (int k = i; k <= j; k++) {
                    lo = Math.min(lo, arr[k]);
                    hi = Math.max(hi, arr[k]);
                }
                int places = hi - lo + 1;
                int length = j - i + 1;
                if (places == length) best = Math.max(best, length);
            }
        }
        return best;
    }
}
