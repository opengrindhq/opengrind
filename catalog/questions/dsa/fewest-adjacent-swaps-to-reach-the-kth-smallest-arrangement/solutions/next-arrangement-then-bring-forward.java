class Solution {
    public int getMinSwaps(String num, int k) {
        char[] target = num.toCharArray();
        for (int step = 0; step < k; step++) {
            nextArrangement(target);
        }
        char[] cur = num.toCharArray();
        int swaps = 0;
        for (int i = 0; i < cur.length; i++) {
            // The nearest copy of the digit the target needs at position i.
            int j = i;
            while (cur[j] != target[i]) j++;
            for (; j > i; j--) {
                char t = cur[j];
                cur[j] = cur[j - 1];
                cur[j - 1] = t;
                swaps++;
            }
        }
        return swaps;
    }

    // Rewrite a in place as the next larger arrangement of its digits.
    private void nextArrangement(char[] a) {
        int i = a.length - 2;
        while (a[i] >= a[i + 1]) i--;
        int j = a.length - 1;
        while (a[j] <= a[i]) j--;
        char t = a[i];
        a[i] = a[j];
        a[j] = t;
        for (int l = i + 1, r = a.length - 1; l < r; l++, r--) {
            char u = a[l];
            a[l] = a[r];
            a[r] = u;
        }
    }
}
