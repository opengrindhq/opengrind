class Solution {
    public String stringWithoutAaaOrBbb(int a, int b) {
        StringBuilder out = new StringBuilder();
        while (a > 0 || b > 0) {
            char pick = a >= b ? 'a' : 'b';
            int n = out.length();
            // Two of the same letter already at the end: the next one must be the other letter.
            if (n >= 2 && out.charAt(n - 1) == pick && out.charAt(n - 2) == pick) {
                pick = pick == 'a' ? 'b' : 'a';
            }
            if (pick == 'a') {
                a--;
            } else {
                b--;
            }
            out.append(pick);
        }
        return out.toString();
    }
}
