class Solution {
    public boolean isSubsequence(String s, String t) {
        String rest = t;
        for (char c : s.toCharArray()) {
            int k = rest.indexOf(c);
            if (k == -1) return false;
            // Cut just after the match: the next letter of s must come later.
            rest = rest.substring(k + 1);
        }
        return true;
    }
}
