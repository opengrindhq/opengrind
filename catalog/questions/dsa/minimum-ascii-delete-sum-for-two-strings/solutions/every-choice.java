class Solution {
    // Walk big once, matching the letters of small in order.
    private boolean inOrder(String small, String big) {
        int at = 0;
        for (int k = 0; k < big.length(); k++) {
            if (at < small.length() && small.charAt(at) == big.charAt(k)) {
                at++;
            }
        }
        return at == small.length();
    }

    public int minimumDeleteSum(String s1, String s2) {
        int m = s1.length(), n = s2.length();
        int total = 0;
        for (int i = 0; i < m; i++) total += s1.charAt(i);
        for (int j = 0; j < n; j++) total += s2.charAt(j);
        int best = total;
        // Each bit of mask says whether that letter of s1 is kept.
        for (long mask = 0; mask < (1L << m); mask++) {
            StringBuilder built = new StringBuilder();
            int worth = 0;
            for (int i = 0; i < m; i++) {
                if ((mask >> i & 1) == 1) {
                    built.append(s1.charAt(i));
                    worth += s1.charAt(i);
                }
            }
            String kept = built.toString();
            // A kept letter is saved in both strings, so its value comes off the total twice.
            int cost = total - 2 * worth;
            boolean fits = inOrder(kept, s2);
            if (fits && cost < best) {
                best = cost;
            }
        }
        return best;
    }
}
