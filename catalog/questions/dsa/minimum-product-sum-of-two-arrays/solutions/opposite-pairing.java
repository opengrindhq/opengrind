class Solution {
    public long minProductSum(int[] a, int[] b) {
        // Only which values meet matters, so work on sorted copies and leave b as given.
        int[] smallFirst = a.clone();
        Arrays.sort(smallFirst);
        int[] largeFirst = b.clone();
        Arrays.sort(largeFirst);
        // Arrays.sort puts the smallest first, so turn b's copy round.
        for (int lo = 0, hi = largeFirst.length - 1; lo < hi; lo++, hi--) {
            int kept = largeFirst[lo];
            largeFirst[lo] = largeFirst[hi];
            largeFirst[hi] = kept;
        }
        long total = 0;
        for (int i = 0; i < smallFirst.length; i++) {
            long product = (long) smallFirst[i] * largeFirst[i];
            total += product;
        }
        return total;
    }
}
