class Solution {
    private long total = 0;

    // Fill the places from `place` on in every way, then check the whole arrangement.
    private void arrange(int[] p, int place) {
        if (place == p.length) {
            for (int i = 0; i < p.length; i++) {
                if (p[i] == i) return;
            }
            total++;
            return;
        }
        for (int i = place; i < p.length; i++) {
            swap(p, place, i);
            arrange(p, place + 1);
            swap(p, place, i);
        }
    }

    private void swap(int[] p, int a, int b) {
        int held = p[a];
        p[a] = p[b];
        p[b] = held;
    }

    public int countDerangements(int n) {
        final long MOD = 1000000007L;
        // Items and places are both numbered from 0 here.
        int[] p = new int[n];
        for (int i = 0; i < n; i++) p[i] = i;
        total = 0;
        arrange(p, 0);
        return (int) (total % MOD);
    }
}
