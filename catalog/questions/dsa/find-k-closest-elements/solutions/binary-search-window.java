import java.util.Arrays;

class Solution {
    public int[] findClosestElements(int[] arr, int k, int x) {
        int lo = 0, hi = arr.length - k;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            int first = arr[mid];
            int after = arr[mid + k];
            int firstGap = Math.abs(x - first);
            int afterGap = Math.abs(after - x);
            if (firstGap > afterGap) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return Arrays.copyOfRange(arr, lo, lo + k);
    }
}
