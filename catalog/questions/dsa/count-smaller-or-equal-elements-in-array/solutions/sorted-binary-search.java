class Solution {
    public int[] countSmallerOrEqual(int[] a, int[] b) {
        int[] sortedB = b.clone();
        Arrays.sort(sortedB);
        int[] result = new int[a.length];
        for (int i = 0; i < a.length; i++) {
            int x = a[i];
            // The count for x is always between lo and hi.
            int lo = 0, hi = sortedB.length;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                int value = sortedB[mid];
                if (value <= x) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            int count = lo;
            result[i] = count;
        }
        return result;
    }
}
