class Solution {
    public int[] findSubarray(int[] arr) {
        int n = arr.length;
        int lo = 0, hi = 0;
        for (int j = 1; j < n; j++) {
            if ((long) arr[j] - j - ((long) arr[lo] - lo) >= 2) return new int[]{lo + 1, j + 1};
            if ((long) arr[hi] + hi - ((long) arr[j] + j) >= 2) return new int[]{hi + 1, j + 1};
            if ((long) arr[j] - j < (long) arr[lo] - lo) lo = j;
            if ((long) arr[j] + j > (long) arr[hi] + hi) hi = j;
        }
        return new int[]{-1, -1};
    }
}
