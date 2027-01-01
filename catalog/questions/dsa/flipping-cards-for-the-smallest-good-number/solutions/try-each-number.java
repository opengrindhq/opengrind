class Solution {
    public int smallestGoodNumber(int[] fronts, int[] backs) {
        int n = fronts.length;
        int[] up = new int[n];
        int best = 0;
        for (int i = 0; i < n; i++)
            for (int v : new int[] {fronts[i], backs[i]}) {
                // Lay every card that has v with v face down, and read what faces up.
                boolean showing = false;
                for (int k = 0; k < n; k++) {
                    up[k] = fronts[k] == v ? backs[k] : fronts[k];
                    if (up[k] == v) showing = true;
                }
                if (!showing && (best == 0 || v < best)) best = v;
            }
        return best;
    }
}
