class Solution {
    public String stringWithoutAaaOrBbb(int a, int b) {
        StringBuilder out = new StringBuilder();
        while (a > 0 || b > 0) {
            char bigger = a >= b ? 'a' : 'b'; // level piles: a goes first
            char pick = bigger;
            int n = out.length();
            // The last two letters are both this one: it waits, and the other letter goes in.
            if (n >= 2 && out.charAt(n - 1) == bigger && out.charAt(n - 2) == bigger) {
                pick = bigger == 'a' ? 'b' : 'a';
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
