class Solution {
    public String findLexSmallestString(String s, int a, int b) {
        int n = s.length();
        int step = gcd(b, n);
        int unit = gcd(a, 10);
        String best = null;
        for (int turn = 0; turn < n; turn += step) {
            String rotated = s.substring(n - turn) + s.substring(0, n - turn);
            for (int evenAdd = 0; evenAdd < 10; evenAdd += unit) {
                // Only an odd rotation can move a digit from an even position to an odd one.
                if (b % 2 == 0 && evenAdd != 0) continue;
                for (int oddAdd = 0; oddAdd < 10; oddAdd += unit) {
                    char[] cand = new char[n];
                    for (int i = 0; i < n; i++) {
                        int shift = (i % 2 == 0) ? evenAdd : oddAdd;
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
