class Solution {
    public int kthElement(int[] a, int[] b, int k) {
        int i = 0, j = 0;
        int last = -1;
        for (int taken = 1; taken <= k; taken++) {
            // Take from a when b is used up, or when a's front is no bigger.
            if (j >= b.length || (i < a.length && a[i] <= b[j])) {
                last = a[i];
                i++;
            } else {
                last = b[j];
                j++;
            }
        }
        return last;
    }
}
