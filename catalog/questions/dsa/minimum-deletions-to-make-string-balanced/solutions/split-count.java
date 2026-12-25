class Solution {
    public int minimumDeletions(String s) {
        int n = s.length();
        int best = n;
        for (int split = 0; split <= n; split++) {
            // Before the split only a's may stay, and from the split on only b's may stay.
            int bLeft = 0;
            int aRight = 0;
            for (int i = 0; i < n; i++) {
                if (i < split && s.charAt(i) == 'b') {
                    bLeft++;
                }
                if (i >= split && s.charAt(i) == 'a') {
                    aRight++;
                }
            }
            int cost = bLeft + aRight;
            best = Math.min(best, cost);
        }
        return best;
    }
}
