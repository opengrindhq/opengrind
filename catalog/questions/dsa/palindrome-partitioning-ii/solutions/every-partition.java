class Solution {
    public int minCut(String s) {
        int cuts = pieces(s, 0) - 1;  // a cut falls between two pieces, so there is one fewer
        return cuts;
    }

    // Fewest palindromes that s from `start` on can be cut into, trying every one that could come first.
    private int pieces(String s, int start) {
        int n = s.length();
        if (start == n) {
            return 0;
        }
        int best = n;
        for (int end = start + 1; end <= n; end++) {
            String piece = s.substring(start, end);
            if (piece.contentEquals(new StringBuilder(piece).reverse())) {
                int rest = pieces(s, end);
                int count = 1 + rest;
                best = Math.min(best, count);
            }
        }
        return best;
    }
}
