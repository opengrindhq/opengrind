class Solution {
    public int maxAfterOr(int[] a) {
        int[] orByParity = new int[2];
        int best = 0;
        for (int i = 0; i < a.length; i++) {
            int carried = orByParity[i % 2];
            int reach = carried | a[i];
            orByParity[i % 2] = reach;
            best = Math.max(best, reach);
        }
        return best;
    }
}
