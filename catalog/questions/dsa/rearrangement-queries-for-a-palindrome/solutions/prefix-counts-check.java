import java.util.*;

class Solution {
    public boolean[] canMakePalindromeQueries(String s, int[][] queries) {
        int n = s.length(), half = n / 2;
        // left[k][c]: count of letter c in s[0..k-1]; right[k][c]: count of c among their mirror partners.
        int[][] left = new int[half + 1][26];
        int[][] right = new int[half + 1][26];
        int[] bad = new int[half + 1];
        for (int i = 0; i < half; i++) {
            char partner = s.charAt(n - 1 - i);
            for (int ch = 0; ch < 26; ch++) {
                left[i + 1][ch] = left[i][ch];
                right[i + 1][ch] = right[i][ch];
            }
            left[i + 1][s.charAt(i) - 'a']++;
            right[i + 1][partner - 'a']++;
            bad[i + 1] = bad[i] + (s.charAt(i) != partner ? 1 : 0);
        }

        boolean[] answer = new boolean[queries.length];
        for (int qi = 0; qi < queries.length; qi++) {
            int[] q = queries[qi];
            int aLo = q[0], aHi = q[1] + 1;
            int bLo = n - 1 - q[3], bHi = n - q[2];
            int xLo = Math.max(aLo, bLo), xHi = Math.min(aHi, bHi);
            int touched = badIn(bad, aLo, aHi) + badIn(bad, bLo, bHi) - badIn(bad, xLo, xHi);
            if (touched != bad[half]) {
                answer[qi] = false;
                continue;
            }
            boolean ok = true;
            for (int ch = 0; ch < 26 && ok; ch++) {
                int needA = inRange(left, aLo, aHi, ch) - inRange(right, aLo, aHi, ch) + inRange(right, xLo, xHi, ch);
                int needB = inRange(right, bLo, bHi, ch) - inRange(left, bLo, bHi, ch) + inRange(left, xLo, xHi, ch);
                if (needA != needB || needA < 0) {
                    ok = false;
                }
            }
            answer[qi] = ok;
        }
        return answer;
    }

    private static int inRange(int[][] pre, int lo, int hi, int ch) {
        return lo < hi ? pre[hi][ch] - pre[lo][ch] : 0;
    }

    private static int badIn(int[] pre, int lo, int hi) {
        return lo < hi ? pre[hi] - pre[lo] : 0;
    }
}
