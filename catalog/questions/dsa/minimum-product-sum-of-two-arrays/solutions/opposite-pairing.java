class Solution {
    public long minProductSum(int[] a, int[] b) {
        // Only which values meet matters, so work on sorted copies and leave b as given.
        int[] smallFirst = a.clone();
        int[] sortedB = b.clone();
        Arrays.sort(smallFirst);
        Arrays.sort(sortedB);
        int n = smallFirst.length;
        long total = 0;
        for (int i = 0; i < n; i++) {
            // Smallest of a meets largest of b.
            total += (long) smallFirst[i] * sortedB[n - 1 - i];
        }
        return total;
    }
}
