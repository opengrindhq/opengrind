class Solution {
    public int getMinSwaps(String num, int k) {
        char[] target = num.toCharArray();
        for (int step = 1; step <= k; step++) {
            nextArrangement(target);
        }
        char[] cur = num.toCharArray();
        int swaps = 0;
        for (int place = 0; place < cur.length; place++) {
            // The nearest copy of the digit the target needs at this place.
            int nearest = place;
            while (cur[nearest] != target[place]) nearest++;
            int moves = nearest - place;
            for (int p = nearest; p > place; p--) {
                swap(cur, p, p - 1);
            }
            swaps += moves;
        }
        return swaps;
    }

    // Rewrite a in place as the next larger arrangement of its digits.
    private void nextArrangement(char[] a) {
        int last = a.length - 1;
        int i = last - 1;
        while (a[i] >= a[i + 1]) i--;
        int tail = i + 1;
        int j = last;
        while (a[j] <= a[i]) j--;
        swap(a, i, j);
        for (int lo = tail, hi = last; lo < hi; lo++, hi--) {
            swap(a, lo, hi);
        }
    }

    private void swap(char[] a, int x, int y) {
        char t = a[x];
        a[x] = a[y];
        a[y] = t;
    }
}
