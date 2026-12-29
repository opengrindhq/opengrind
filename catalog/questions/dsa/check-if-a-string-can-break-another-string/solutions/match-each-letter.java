class Solution {
    public boolean checkIfCanBreak(String s1, String s2) {
        int n = s1.length();
        // Can x, rearranged, be level with or later than y at every position? Try both directions.
        for (int way = 0; way < 2; way++) {
            String x = way == 0 ? s1 : s2;
            String y = way == 0 ? s2 : s1;
            boolean[] used = new boolean[n];
            int matched = 0;
            for (int i = 0; i < n; i++) {
                int best = -1;  // the earliest unused letter of x that is not earlier than y[i]
                for (int j = 0; j < n; j++) {
                    if (!used[j] && x.charAt(j) >= y.charAt(i) && (best == -1 || x.charAt(j) < x.charAt(best))) best = j;
                }
                if (best == -1) break;
                used[best] = true;
                matched++;
            }
            if (matched == n) return true;
        }
        return false;
    }
}
