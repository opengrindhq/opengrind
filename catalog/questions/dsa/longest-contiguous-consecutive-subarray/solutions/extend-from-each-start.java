class Solution {
    public int longestConsecutiveSubarray(int[] arr) {
        int n = arr.length;
        int best = 0;
        for (int i = 0; i < n; i++) {
            int lo = arr[i], hi = arr[i];
            for (int j = i; j < n; j++) {
                int value = arr[j];
                lo = Math.min(lo, value);
                hi = Math.max(hi, value);
                int places = hi - lo + 1;
                int length = j - i + 1;
                if (places == length) best = Math.max(best, length);
            }
        }
        return best;
    }
}
