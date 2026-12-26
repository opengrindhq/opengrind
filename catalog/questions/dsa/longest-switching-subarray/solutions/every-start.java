class Solution {
    public int longestSwitchingSubarray(int[] arr) {
        int n = arr.length;
        int best = 0;
        for (int start = 0; start < n; start++) {
            int end = start;
            while (end + 1 < n && (end + 1 - start < 2 || arr[end + 1] == arr[end - 1])) {
                end++;
            }
            int length = end - start + 1;
            best = Math.max(best, length);
        }
        return best;
    }
}
