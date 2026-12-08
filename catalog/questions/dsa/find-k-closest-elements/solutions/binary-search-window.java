class Solution {
    public int[] findClosestElements(int[] arr, int k, int x) {
        int lo = 0, hi = arr.length - k;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (Math.abs(x - arr[mid]) > Math.abs(arr[mid + k] - x)) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return Arrays.copyOfRange(arr, lo, lo + k);
    }
}
