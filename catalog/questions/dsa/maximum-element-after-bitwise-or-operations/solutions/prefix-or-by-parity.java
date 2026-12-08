class Solution {
    public int maxAfterOr(int[] a) {
        int[] orByParity = new int[2];
        int best = 0;
        for (int i = 0; i < a.length; i++) {
            orByParity[i % 2] |= a[i];
            best = Math.max(best, orByParity[i % 2]);
        }
        return best;
    }
}
