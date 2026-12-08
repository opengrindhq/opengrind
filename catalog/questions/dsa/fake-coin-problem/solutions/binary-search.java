class Solution {
    public int findFakeCoin(int[] prefixSums) {
        int lo = 0, hi = prefixSums.length - 1;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (prefixSums[mid] == mid) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
}
