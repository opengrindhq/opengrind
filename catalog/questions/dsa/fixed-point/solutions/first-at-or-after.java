class Solution {
    public int fixedPoint(int[] arr) {
        int lo = 0, hi = arr.length;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int value = arr[mid];
            // The gap never falls from left to right, so its sign says which side to drop.
            int gap = value - mid;
            if (gap >= 0) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        // lo is the first position whose gap isn't negative, if there is one. It matches only if the gap is 0.
        return (lo < arr.length && arr[lo] == lo) ? lo : -1;
    }
}
