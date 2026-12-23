class Solution {
    public boolean isMatch(String s, String p) {
        int n = s.length(), m = p.length();
        int i = 0, j = 0, starJ = -1, starI = 0;
        while (i < n) {
            char letter = s.charAt(i);
            // Nothing is wanted once the pattern has run out, so the text left over counts as a mismatch.
            char want = j < m ? p.charAt(j) : '\0';
            if (want == '?' || want == letter) {
                i++;
                j++;
            } else if (want == '*') {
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
