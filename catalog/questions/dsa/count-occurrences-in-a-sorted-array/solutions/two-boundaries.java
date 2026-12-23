class Solution {
    // The first position whose value is at least x, or arr.length if there is none.
    private static int firstAtLeast(int[] arr, int x) {
        int lo = 0, hi = arr.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            int value = arr[mid];
            if (value < x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    public int countOccurrences(int[] arr, int target) {
        int start = firstAtLeast(arr, target);    // how many values are below target
        int end = firstAtLeast(arr, target + 1);  // how many values are target or less
        return end - start;
    }
}
