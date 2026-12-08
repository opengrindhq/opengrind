class Solution {
    public int missingNumber(int[] arr) {
        long first = arr[0];
        int n = arr.length;
        long step = ((long) arr[n - 1] - first) / n;
        int lo = 0, hi = n - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (arr[mid] == first + mid * step) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return (int) (first + lo * step);
    }
}
