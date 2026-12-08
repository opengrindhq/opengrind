class Solution {
    public boolean isScramble(String s1, String s2) {
        int n = s1.length();
        byte[][][] memo = new byte[n][n][n + 1];
        return solve(s1, s2, 0, 0, n, memo);
    }

    private boolean solve(String s1, String s2, int a, int b, int len, byte[][][] memo) {
        if (memo[a][b][len] != 0) {
            return memo[a][b][len] == 1;
        }
        boolean ok = false;
        if (s1.substring(a, a + len).equals(s2.substring(b, b + len))) {
            ok = true;
        } else if (sortedLetters(s1, a, len).equals(sortedLetters(s2, b, len))) {
            for (int cut = 1; cut < len && !ok; cut++) {
                if (solve(s1, s2, a, b, cut, memo) && solve(s1, s2, a + cut, b + cut, len - cut, memo)) {
                    ok = true;
                } else if (solve(s1, s2, a, b + len - cut, cut, memo)
                        && solve(s1, s2, a + cut, b, len - cut, memo)) {
                    ok = true;
                }
            }
        }
        memo[a][b][len] = (byte) (ok ? 1 : 2);
        return ok;
    }

    private String sortedLetters(String s, int from, int len) {
        char[] letters = s.substring(from, from + len).toCharArray();
        Arrays.sort(letters);
        return new String(letters);
    }
}
