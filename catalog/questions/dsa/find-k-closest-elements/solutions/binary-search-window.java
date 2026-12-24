import java.util.Arrays;

class Solution {
    public int[] findClosestElements(int[] arr, int k, int x) {
        int lo = 0, hi = arr.length - k;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            int first = arr[mid];
            int after = arr[mid + k];
            // No abs: when both values are equal and below x, the search must move right.
            int firstGap = x - first;
            int afterGap = after - x;
            if (firstGap > afterGap) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return Arrays.copyOfRange(arr, lo, lo + k);
    }
}
