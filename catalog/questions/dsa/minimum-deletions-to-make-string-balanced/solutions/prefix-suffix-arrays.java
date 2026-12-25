class Solution {
    public int minimumDeletions(String s) {
        int n = s.length();
        // bBefore[k] counts the b's in the first k letters.
        int[] bBefore = new int[n + 1];
        for (int i = 0; i < n; i++) {
            bBefore[i + 1] = bBefore[i] + (s.charAt(i) == 'b' ? 1 : 0);
        }
        // aAfter[k] counts the a's from position k to the end.
        int[] aAfter = new int[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            aAfter[i] = aAfter[i + 1] + (s.charAt(i) == 'a' ? 1 : 0);
        }
        int best = n;
        for (int split = 0; split <= n; split++) {
            int bLeft = bBefore[split];
            int aRight = aAfter[split];
            int cost = bLeft + aRight;
            best = Math.min(best, cost);
        }
        return best;
    }
}
