class Solution {
    // Looks for the letters of part in s, in order, from the front of s.
    private boolean isSubsequence(String part, String s) {
        int found = 0;
        for (int i = 0; i < s.length() && found < part.length(); i++) {
            if (s.charAt(i) == part.charAt(found)) found++;
        }
        return found == part.length();
    }

    public int appendCharacters(String s, String t) {
        for (int length = t.length(); length >= 0; length--) {
            String prefix = t.substring(0, length);
            if (isSubsequence(prefix, s)) return t.length() - length;
        }
        return t.length();
    }
}
