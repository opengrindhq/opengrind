class Solution {
    public int findTheDistanceValue(int[] arr1, int[] arr2, int d) {
        int[] ordered = arr2.clone();
        java.util.Arrays.sort(ordered);
        int count = 0;
        for (int x : arr1) {
            // The first entry at or above x. pos is the length when there is none.
            int pos = lowerBound(ordered, x);
            boolean clear = true;
            // Only the entry on each side of x can be the nearest one.
            if (pos < ordered.length) {
                int gapAbove = ordered[pos] - x;
                if (gapAbove <= d) clear = false;
            }
            if (pos > 0) {
                int gapBelow = x - ordered[pos - 1];
                if (gapBelow <= d) clear = false;
            }
            if (clear) count++;
        }
        return count;
    }

    private int lowerBound(int[] values, int target) {
        int lo = 0, hi = values.length;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (values[mid] < target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
