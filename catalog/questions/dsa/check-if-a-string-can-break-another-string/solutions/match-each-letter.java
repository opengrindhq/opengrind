class Solution {
    // Can x, rearranged, be level with or later than y at every position?
    private boolean canBreak(String x, String y) {
        int n = x.length();
        boolean[] used = new boolean[n];
        for (int i = 0; i < n; i++) {
            int best = -1;  // the earliest unused letter of x that is not earlier than y[i]
            for (int j = 0; j < n; j++) {
                if (!used[j] && x.charAt(j) >= y.charAt(i) && (best == -1 || x.charAt(j) < x.charAt(best))) best = j;
            }
            if (best == -1) return false;
            used[best] = true;
        }
        return true;
    }

    public boolean checkIfCanBreak(String s1, String s2) {
        return canBreak(s1, s2) || canBreak(s2, s1);
    }
}
