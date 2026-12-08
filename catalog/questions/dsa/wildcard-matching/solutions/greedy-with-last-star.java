class Solution {
    public boolean isMatch(String s, String p) {
        int n = s.length(), m = p.length();
        int i = 0, j = 0, starJ = -1, starI = 0;
        while (i < n) {
            if (j < m && (p.charAt(j) == '?' || p.charAt(j) == s.charAt(i))) {
                i++;
                j++;
            } else if (j < m && p.charAt(j) == '*') {
                starJ = j;
                starI = i;
                j++;
            } else if (starJ != -1) {
                j = starJ + 1;
                starI++;
                i = starI;
            } else {
                return false;
            }
        }
        while (j < m && p.charAt(j) == '*') {
            j++;
        }
        return j == m;
    }
}
