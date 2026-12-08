class Solution {
    public int[] countSmallerOrEqual(int[] a, int[] b) {
        int[] sortedB = b.clone();
        Arrays.sort(sortedB);
        int[] result = new int[a.length];
        for (int i = 0; i < a.length; i++) {
            int x = a[i];
            int lo = 0, hi = sortedB.length;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (sortedB[mid] <= x) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            result[i] = lo;
        }
        return result;
    }
}
