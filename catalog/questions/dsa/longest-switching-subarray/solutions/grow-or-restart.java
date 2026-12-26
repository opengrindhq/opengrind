class Solution {
    public int longestSwitchingSubarray(int[] arr) {
        int n = arr.length;
        int best = 1;
        int left = 0;
        for (int right = 1; right < n; right++) {
            if (!(right - 2 >= left && arr[right] == arr[right - 2])) {
                left = right - 1;
            }
            int length = right - left + 1;
            best = Math.max(best, length);
        }
        return best;
    }
}
