class Solution {
    public int findTheDistanceValue(int[] arr1, int[] arr2, int d) {
        int[] ordered = arr2.clone();
        java.util.Arrays.sort(ordered);
        int count = 0;
        for (int x : arr1) {
            int pos = lowerBound(ordered, x);
            boolean clear = true;
            // The two entries around the insertion point are the only candidates for being close.
            if (pos < ordered.length && ordered[pos] - x <= d) clear = false;
            if (pos > 0 && x - ordered[pos - 1] <= d) clear = false;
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
