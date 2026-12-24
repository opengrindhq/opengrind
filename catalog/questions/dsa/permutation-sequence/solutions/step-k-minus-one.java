class Solution {
    public String getPermutation(int n, int k) {
        int[] arrangement = new int[n];
        for (int i = 0; i < n; i++) arrangement[i] = i + 1;
        for (int position = 2; position <= k; position++) {
            nextArrangement(arrangement);
        }
        StringBuilder out = new StringBuilder();
        for (int digit : arrangement) out.append(digit);
        return out.toString();
    }

    private void nextArrangement(int[] a) {
        int i = a.length - 2;
        while (a[i] >= a[i + 1]) i--; // the rightmost digit with a larger one after it
        int j = a.length - 1;
        while (a[j] <= a[i]) j--; // the smallest larger digit to its right
        swap(a, i, j);
        for (int lo = i + 1, hi = a.length - 1; lo < hi; lo++, hi--) swap(a, lo, hi);
    }

    private void swap(int[] a, int x, int y) {
        int held = a[x];
        a[x] = a[y];
        a[y] = held;
    }
}
