class Solution {
    // starts[i]: longest palindrome beginning at i. ends[j + 1]: longest palindrome ending at j.
    private static void reach(String word, int[] starts, int[] ends) {
        int n = word.length();
        for (int centre = 0; centre < 2 * n - 1; centre++) {
            int left = centre / 2, right = (centre + 1) / 2;
            while (left >= 0 && right < n && word.charAt(left) == word.charAt(right)) {
                int length = right - left + 1;
                starts[left] = Math.max(starts[left], length);
                ends[right + 1] = Math.max(ends[right + 1], length);
                left--;
                right++;
            }
        }
    }

    public int longestJoinedPalindrome(String s, String t) {
        int n = s.length(), m = t.length();
        int[] startsS = new int[n + 1], endsS = new int[n + 1];
        int[] startsT = new int[m + 1], endsT = new int[m + 1];
        reach(s, startsS, endsS);
        reach(t, startsT, endsT);
        int best = 0;
        for (int v : startsS) best = Math.max(best, v);
        for (int v : endsT) best = Math.max(best, v);

        int[][] fromT = new int[m][];
        for (int e = 0; e < m; e++) {
            int top = Math.min(n, e + 1);
            fromT[e] = new int[top + 1];
            for (int p = 1; p <= top; p++) {
                fromT[e][p] = Math.max(fromT[e][p - 1], 2 * p + endsT[e - p + 1]);
            }
        }

        int[] run = new int[m + 1];
        for (int i = n - 1; i >= 0; i--) {
            int topS = Math.min(m, n - i);
            int[] fromS = new int[topS + 1];
            for (int q = 1; q <= topS; q++) {
                fromS[q] = Math.max(fromS[q - 1], 2 * q + startsS[i + q]);
            }
            int[] nxt = new int[m + 1];
            for (int e = 0; e < m; e++) {
                if (s.charAt(i) == t.charAt(e)) {
                    int length = run[e] + 1;
                    nxt[e + 1] = length;
                    best = Math.max(best, Math.max(fromT[e][length], fromS[length]));
                }
            }
            run = nxt;
        }
        return best;
    }
}
