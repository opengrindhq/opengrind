class Solution {
    public int findLengthOfShortestSubarray(int[] arr) {
        int n = arr.length;
        // The sorted run that reaches the right end starts at r.
        int r = n - 1;
        while (r > 0 && arr[r - 1] <= arr[r]) r--;
        int best = r;  // removing everything before r always works
        for (int left = 0; left < r && (left == 0 || arr[left - 1] <= arr[left]); left++) {
            while (r < n && arr[r] < arr[left]) r++;
            best = Math.min(best, r - left - 1);
        }
        return best;
    }
}
