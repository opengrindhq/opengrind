class Solution {
    public boolean isMatch(String s, String p) {
        return matchFrom(s, p, 0, 0);
    }

    private boolean matchFrom(String s, String p, int i, int j) {
        int n = s.length(), m = p.length();
        // Plain characters and question marks are matched one at a time; each star tries every place it could stop.
        while (j < m && p.charAt(j) != '*') {
            if (i < n && (p.charAt(j) == '?' || p.charAt(j) == s.charAt(i))) {
                i++;
                j++;
            } else {
                return false;
            }
        }
        if (j == m) {
            return i == n;
        }
        for (int stop = i; stop <= n; stop++) {
            // The star takes the text from i up to, not including, stop.
            boolean matched = matchFrom(s, p, stop, j + 1);
            if (matched) {
                return true;
            }
        }
        return false;
    }
}
