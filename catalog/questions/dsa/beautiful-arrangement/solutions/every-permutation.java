class Solution {
    public int countArrangement(int n) {
        int[] perm = new int[n];
        for (int i = 0; i < n; i++) perm[i] = i + 1;
        int count = 0;
        do {
            boolean beautiful = true;
            for (int pos = 1; pos <= n; pos++) {
                int v = perm[pos - 1];
                if (v % pos != 0 && pos % v != 0) {  // one bad position is enough
                    beautiful = false;
                    break;
                }
            }
            if (beautiful) count++;
        } while (nextPermutation(perm));
        return count;
    }

    // Turns perm into the next ordering, smallest first. Returns false after the last one.
    private boolean nextPermutation(int[] perm) {
        int i = perm.length - 2;
        while (i >= 0 && perm[i] > perm[i + 1]) i--;
        if (i < 0) return false;
        int j = perm.length - 1;
        while (perm[j] < perm[i]) j--;
        swap(perm, i, j);
        for (int a = i + 1, b = perm.length - 1; a < b; a++, b--) swap(perm, a, b);
        return true;
    }

    private void swap(int[] perm, int a, int b) {
        int t = perm[a];
        perm[a] = perm[b];
        perm[b] = t;
    }
}
