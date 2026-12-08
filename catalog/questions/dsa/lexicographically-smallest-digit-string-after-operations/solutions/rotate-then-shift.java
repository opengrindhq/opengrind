class Solution {
    public String findLexSmallestString(String s, int a, int b) {
        int n = s.length();
        int step = gcd(b, n);
        int unit = gcd(a, 10);
        String best = null;
        for (int r = 0; r < n; r += step) {
            String rotated = s.substring(n - r) + s.substring(0, n - r);
            for (int c0 = 0; c0 < 10; c0 += unit) {
                // Only an odd rotation can move a digit from an even position to an odd one.
                if (b % 2 == 0 && c0 != 0) continue;
                for (int c1 = 0; c1 < 10; c1 += unit) {
                    char[] cand = new char[n];
                    for (int i = 0; i < n; i++) {
                        int shift = (i % 2 == 0) ? c0 : c1;
                        cand[i] = (char) ('0' + (rotated.charAt(i) - '0' + shift) % 10);
                    }
                    String text = new String(cand);
                    if (best == null || text.compareTo(best) < 0) best = text;
                }
            }
        }
        return best;
    }

    private static int gcd(int x, int y) {
        return y == 0 ? x : gcd(y, x % y);
    }
}
