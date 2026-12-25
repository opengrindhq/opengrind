class Solution {
    public int[] diStringMatch(String s) {
        int n = s.length();
        int[] perm = new int[n + 1];
        for (int k = 0; k <= n; k++) perm[k] = k;
        do {
            int i = 0;  // the first letter this order breaks
            while (i < n && (perm[i] < perm[i + 1]) == (s.charAt(i) == 'I')) i++;
            if (i == n) return perm;
        } while (nextOrder(perm));
        return new int[0];
    }

    // Changes perm to the next order in dictionary order. False when there is none.
    private boolean nextOrder(int[] perm) {
        int a = perm.length - 2;
        while (a >= 0 && perm[a] > perm[a + 1]) a--;
        if (a < 0) return false;
        int b = perm.length - 1;
        while (perm[b] < perm[a]) b--;
        swap(perm, a, b);
        for (int lo = a + 1, hi = perm.length - 1; lo < hi; lo++, hi--) swap(perm, lo, hi);
        return true;
    }

    private void swap(int[] perm, int a, int b) {
        int kept = perm[a];
        perm[a] = perm[b];
        perm[b] = kept;
    }
}
