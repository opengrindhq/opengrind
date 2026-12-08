class Solution {
    private static int firstAtLeast(int[] arr, int v) {
        int lo = 0, hi = arr.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (arr[mid] < v) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    public int countOccurrences(int[] arr, int target) {
        return firstAtLeast(arr, target + 1) - firstAtLeast(arr, target);
    }
}
