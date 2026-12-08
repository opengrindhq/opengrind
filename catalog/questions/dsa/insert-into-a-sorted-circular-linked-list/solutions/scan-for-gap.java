class Solution {
    public int[] insertIntoCircle(int[] circle, int insertVal) {
        int n = circle.length;
        if (n == 0) {
            return new int[] {insertVal};
        }
        for (int k = 0; k < n; k++) {
            int cur = circle[k], nxt = circle[(k + 1) % n];
            boolean fits = cur <= insertVal && insertVal <= nxt;
            boolean atDrop = cur > nxt && (insertVal >= cur || insertVal <= nxt);
            if (fits || atDrop) {
                int[] out = new int[n + 1];
                for (int i = 0; i <= k; i++) out[i] = circle[i];
                out[k + 1] = insertVal;
                for (int i = k + 1; i < n; i++) out[i + 1] = circle[i];
                return out;
            }
        }
        // No drop at all means every value is equal, so any spot works.
        int[] out = new int[n + 1];
        out[0] = circle[0];
        out[1] = insertVal;
        for (int i = 1; i < n; i++) out[i + 1] = circle[i];
        return out;
    }
}
