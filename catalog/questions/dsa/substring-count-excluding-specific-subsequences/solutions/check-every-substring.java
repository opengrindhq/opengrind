class Solution {
    private boolean hasSubsequence(String text, String pattern) {
        int matched = 0;
        for (int i = 0; i < text.length(); i++) {
            if (text.charAt(i) == pattern.charAt(matched)) {
                matched++;
                if (matched == pattern.length()) {
                    return true;
                }
            }
        }
        return false;
    }

    public int countSubstrings(String s, String t) {
        int n = s.length();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int good = 0;
            for (int end = start; end < n; end++) {
                if (!hasSubsequence(s.substring(start, end + 1), t)) {
                    good++;
                }
            }
            total += good;
        }
        return total;
    }
}
