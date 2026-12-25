class Solution {
    public int kInversePairs(int n, int k) {
        final long MOD = 1_000_000_007L;
        long count = 0;
        int[] arrangement = new int[n];
        for (int i = 0; i < n; i++) arrangement[i] = i + 1;
        do {
            int pairs = 0;
            for (int i = 0; i < n; i++) {
                for (int j = i + 1; j < n; j++) {
                    if (arrangement[i] > arrangement[j]) pairs++;
                }
            }
            if (pairs == k) count++;
        } while (nextArrangement(arrangement));
        return (int) (count % MOD);
    }

    // Moves to the next arrangement in dictionary order. Returns false after the last one.
    private boolean nextArrangement(int[] a) {
        int i = a.length - 2;
        while (i >= 0 && a[i] > a[i + 1]) i--;
        if (i < 0) return false;
        int j = a.length - 1;
        while (a[j] < a[i]) j--;
        swap(a, i, j);
        for (int left = i + 1, right = a.length - 1; left < right; left++, right--) swap(a, left, right);
        return true;
    }

    private void swap(int[] a, int i, int j) {
        int kept = a[i];
        a[i] = a[j];
        a[j] = kept;
    }
}
