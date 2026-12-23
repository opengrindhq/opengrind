class Solution {
    private String s, p;

    public boolean isMatch(String s, String p) {
        this.s = s;
        this.p = p;
        boolean answer = go(0, 0);
        return answer;
    }

    // Does the text from letter i on match the pattern from place j on?
    private boolean go(int i, int j) {
        int m = s.length(), n = p.length();
        String choice;
        boolean matches;
        if (j == n) {
            matches = i == m;
            return matches;
        }
        boolean first = i < m && (p.charAt(j) == s.charAt(i) || p.charAt(j) == '.');
        if (j + 1 < n && p.charAt(j + 1) == '*') {
            choice = "skip"; // zero copies: move past the letter and its star
            boolean skip = go(i, j + 2);
            choice = "take"; // one more copy: use up a letter and stay at the same star
            boolean take = !skip && first && go(i + 1, j);
            matches = skip || take;
        } else {
            choice = "match";
            matches = first && go(i + 1, j + 1);
        }
        return matches;
    }
}
